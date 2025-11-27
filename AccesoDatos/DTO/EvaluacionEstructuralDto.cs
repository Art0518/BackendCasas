using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class EvaluacionEstructuralDto
    {
        public int IdEvaluacion { get; set; }
        public int IdPropiedad { get; set; }
        public string UsoEdificacion { get; set; }
        public decimal? AlturaPromedioPisos { get; set; }
        public decimal? EspesorPromedioMampuesto { get; set; }
        public bool PoseePlanos { get; set; }
        public string PatologiasObservaciones { get; set; }
    }
}
