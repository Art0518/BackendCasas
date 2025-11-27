using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class DatosComparativosDto
    {
        public int IdComparativo { get; set; }
        public int IdPropiedad { get; set; }
        public string SensacionTermica { get; set; }
        public string ConfortVsAbuelos { get; set; }
        public string MaterialViviendaAbuelos { get; set; }
        public int EdadRespondente { get; set; }
        public string RopaViste { get; set; }
        public string Observaciones { get; set; }
    }
}
