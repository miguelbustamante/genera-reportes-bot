using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MofRoboReport
{
    public class Parametros
    {
        public string? AlmacenDefiniciones { get; set; }
        public string? AlmacenReportes { get; set; }
        public string? NombreRDL { get; set; }
        public string? ApiKey { get; set; }
        public string? FolderId { get; set; }
        public string? Signature { get; set; }
        public string? SignatureArea { get; set; }
        public string? AllowDisagrement { get; set; } = "false";
        public string? SendNotification { get; set; } = "true";
        public bool GenerarLog { get; set; } = true;
    }
}
