using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class FachadaDto
    {
        public int IdFachada { get; set; }
        public int IdPropiedad { get; set; }
        public string Orientacion { get; set; }
        public decimal AreaVentana { get; set; }
        public decimal AreaPared { get; set; }
        public decimal Wwr { get; set; }
    }
}
