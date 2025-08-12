using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Reporting.NETCore;
using MofRoboReport;
using MofRoboReport.Data;
using MofRoboReport.Models;
using MofRoboReport.Repositories;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

var host = Host.CreateDefaultBuilder()
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders(); // Clear default logging providers
        logging.AddLog4Net("log4net.config"); // Add Log4Net provider and specify the configuration file
    })
    .Build();

var config = host.Services.GetService<IConfiguration>();
var logger = host.Services.GetService<ILogger<Program>>();

try
{
    if (config != null)
    {
        var connectionString = config.GetConnectionString("EvoDb");
        Parametros parametros = new();
        config.GetSection("Parametros").Bind(parametros);
        var options = new DbContextOptionsBuilder<EpaDbContext>().UseSqlServer(connectionString).Options;
        using var dbContext = new EpaDbContext(options);

        logger.LogInformation("Parameters binded");
        string rdlcFilePath = string.Format("{0}\\{1}", parametros.AlmacenDefiniciones, parametros.NombreRDL);
        Dictionary<string, string> parameters = new Dictionary<string, string>();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding.GetEncoding("windows-1252");
        using var fs = new FileStream(rdlcFilePath, FileMode.Open);
        LocalReport report = new LocalReport();
        report.LoadReportDefinition(fs);
        logger.LogInformation("Report definition loaded");

        var expedientes = await dbContext.EdpEmpleosDePlanillas.FromSqlRaw("SELECT * FROM mof.edp_empleos_de_planilla2").ToListAsync();

        logger.LogInformation($"There are {expedientes.Count} to process");
        foreach (var exp in expedientes)
        {
            var fName = $"{exp.EdpCodigoAlternativo} - {exp.EdpCodigoPlanilla} - {exp.EdpCodtpl}";
            var fileName = $"{exp.EdpCodigoAlternativo} - {exp.EdpCodigoPlanilla} - {exp.EdpCodtpl}.pdf";
            var pathFile = $"{parametros.AlmacenReportes}\\{fileName}";

            try
            {
                var userList = dbContext.DatosComprobantesPago
                    .FromSqlInterpolated($@"
                        EXEC sal.rpe_recibo_pago_small 
                            @codcia={exp.EdpCodcia},
                            @codtpl={exp.EdpCodtpl},
                            @CodigoPlanilla={exp.EdpCodigoPlanilla},
                            @codexp={exp.EdpCodexp},
                            @codcdt={(int?)null},
                            @IgnorarConCorreo={(bool?)true},
                            @codcdc={(int?)null},
                            @username={"admin"}")
                    .ToList();
                var detalleDecimo = dbContext.DatosDecimo
                    .FromSqlInterpolated($@"
                        EXEC mof.sp_get_acum_xiii 
                            @codcia={exp.EdpCodcia},
                            @codtpl={exp.EdpCodtpl},
                            @CodigoPlanilla={exp.EdpCodigoPlanilla},
                            @codexp={exp.EdpCodexp},
                            @codcdt={(int?)null},
                            @IgnorarConCorreo={(bool?)true},
                            @codcdc={(int?)null},
                            @username={"admin"}")
                    .ToList();

                if (userList.Count > 0)
                {
                    report.DataSources.Clear();
                    report.DataSources.Add(new ReportDataSource("DataSet1", userList));
                    report.DataSources.Add(new ReportDataSource("DataSet2", detalleDecimo));
                    var result = report.Render("PDF");


                    File.WriteAllBytes(pathFile, result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                logger.LogError(ex.Message);
                logger.LogError(ex.StackTrace);
                continue;
            }
        }

    }
    else
    {
        Console.WriteLine("No se logro crear la configuración");
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.StackTrace);
    logger.LogError(ex.Message);
    logger.LogError(ex.StackTrace);
}