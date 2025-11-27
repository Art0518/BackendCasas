using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class ComponenteMaterialDto
    {
        public int IdComponente { get; set; }
        public int IdPropiedad { get; set; }
        public string Ubicacion { get; set; }
        public string TipoComponente { get; set; }
        public string Material { get; set; }
        public string Patologia { get; set; }
        public int? CuantificacionPorcentaje { get; set; }
        public bool RequiereIntervencion { get; set; }
        public string Notas { get; set; }
        public string Observaciones { get; set; }
    }
}
