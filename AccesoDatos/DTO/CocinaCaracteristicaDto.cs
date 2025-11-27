using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class CocinaCaracteristicaDto
    {
        public int IdCocina { get; set; }
        public int IdPropiedad { get; set; }
        public bool CocinaInterior { get; set; }
        public bool ExisteVentilacion { get; set; }
        public bool RelacionDirectaDormitorios { get; set; }
        public string FuenteEnergia { get; set; }
        public string Observaciones { get; set; }
    }
}
