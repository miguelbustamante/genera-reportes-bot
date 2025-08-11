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

        var expedientes = await dbContext.EdpEmpleosDePlanillas.Where(x => x.EdpMes == DateTime.Now.Month && x.EdpAnio == DateTime.Now.Year).ToListAsync();

        logger.LogInformation($"There are {expedientes.Count} to process");
        foreach (var exp in expedientes)
        {
            var fName = $"{exp.EdpCodigoAlternativo} - {exp.EdpCodigoPlanilla} - {exp.EdpCodtpl}";
            var fileName = $"{exp.EdpCodigoAlternativo} - {exp.EdpCodigoPlanilla} - {exp.EdpCodtpl}.pdf";
            var pathFile = $"{parametros.AlmacenReportes}\\{fileName}";

            try
            {
                var userList = dbContext.DatosComprobantesPago.FromSqlRaw("sal.rpe_recibo_pago_small_montsof {0}, {1}, {2}, {3}, {4}", exp.EdpCodigoAlternativo, exp.EdpMes, exp.EdpAnio, exp.EdpFrecuencia, exp.EdpCodtpl).ToList();

                if (userList.Count > 0)
                {
                    report.DataSources.Clear();
                    report.DataSources.Add(new ReportDataSource("DataSet1", userList));
                    var result = report.Render("PDF");

                    string url = $"https://api-prod.humand.co/public/api/v1/users/{exp.EdpUniqueId}/documents/files";
                    string filePath = pathFile;
                    string authorizationToken = parametros.ApiKey ?? "";

                    using var httpClient = new HttpClient();

                    using var form = new MultipartFormDataContent();

                    form.Headers.ContentType.MediaType = "multipart/form-data";

                    // Adding file
                    var fileContent = new ByteArrayContent(result);
                    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/pdf");
                    form.Add(fileContent, "file", Uri.EscapeDataString(Path.GetFileName(filePath)));

                    // Adding other form fields
                    form.Add(new StringContent(parametros.FolderId ?? "29225"), "folderId");
                    form.Add(new StringContent(fName), "name");
                    form.Add(new StringContent(parametros.SendNotification ?? "true"), "sendNotification");
                    form.Add(new StringContent(parametros.Signature ?? "SIGNATURE_NOT_NEEDED"), "signatureStatus");
                    form.Add(new StringContent(parametros.SignatureArea ?? "[]"), "signatureCoordinates");
                    form.Add(new StringContent(parametros.AllowDisagrement ?? "false"), "allowDisagreement");

                    //{\"page\": 1, \"x\": 2.5, \"y\": 2.5, \"width\": 2.5, \"height\": 2.5}


                    // Setting up request headers
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authorizationToken);

                    // Sending the request
                    var response = await httpClient.PostAsync(url, form);
                    string responseBody = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {

                        var documentResponse = JsonSerializer.Deserialize<DocumentResponse>(responseBody);

                        if (documentResponse != null)
                        {
                            Console.WriteLine("Response received successfully.");
                            Console.WriteLine($"ID: {documentResponse.Id}");
                            Console.WriteLine($"Name: {documentResponse.Name}");
                            Console.WriteLine($"Source: {documentResponse.Source}");
                            Console.WriteLine($"CreatedAt: {documentResponse.CreatedAt}");
                            Console.WriteLine($"SignatureStatus: {documentResponse.SignatureStatus}");
                            Console.WriteLine($"Extension: {documentResponse.Extension}");
                            Console.WriteLine($"FolderId: {documentResponse.FolderId}");
                            Console.WriteLine($"OwnerId: {documentResponse.OwnerId}");
                            Console.WriteLine($"AllowDisagreement: {documentResponse.AllowDisagreement}");

                            dbContext.TdcTrasferenciaDeComprobantes.Add(new TdcTrasferenciaDeComprobantes
                            {
                                TdcAnio = exp.EdpAnio,
                                TdcCodcia = exp.EdpCodcia,
                                TdcCodigoAlternativo = exp.EdpCodigoAlternativo,
                                TdcCodemp = exp.EdpCodemp,
                                TdcCodexp = exp.EdpCodexp,
                                TdcCodigo = Guid.NewGuid().ToString(),
                                TdcCodigoPlanilla = exp.EdpCodigoPlanilla,
                                TdcCodtpl = exp.EdpCodtpl,
                                TdcFrecuencia = exp.EdpFrecuencia,
                                TdcMes = exp.EdpMes,
                                TdcUid = exp.EdpUniqueId
                            });

                            
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: " + response.StatusCode);
                        Console.WriteLine($"Error: {response.StatusCode}");
                        Console.WriteLine(responseBody);
                        logger.LogError("Error: " + response.StatusCode);
                        logger.LogError(responseBody);
                    }

                    try
                    {
                        var usr = userList.FirstOrDefault();

                        if (usr != null)
                        {
                            var item = new DehDesprendiblesEnHumand
                            {
                                DehCodemp = exp.EdpCodemp,
                                DehCodtpl = exp.EdpCodtpl,
                                DehCodigoPlanilla = usr.RpeCodpla ?? "SinPlanilla",
                                DehFechaGrabacion = DateTime.Now
                            };

                            await dbContext.DehDesprendiblesEnHumands.AddAsync(item);
                            await dbContext.SaveChangesAsync();
                        }
                   
                    }
                    catch (Exception rex)
                    {
                        logger.LogError("Error: " + rex.Message);
                    }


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