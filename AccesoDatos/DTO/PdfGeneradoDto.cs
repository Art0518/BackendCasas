using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class PdfGeneradoDto
    {
        public int IdPdf { get; set; }
        public int IdPropiedad { get; set; }
        public string RutaArchivo { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public int Version { get; set; }
        public string GeneradoPor { get; set; }
    }
}
