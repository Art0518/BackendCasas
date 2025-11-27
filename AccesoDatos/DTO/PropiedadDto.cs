using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class PropiedadDto
    {
        public int IdPropiedad { get; set; }
        public int IdPropietario { get; set; }
        public int IdComunidad { get; set; }

        public int NumeroUsuarios { get; set; }
        public string ComposicionFamiliar { get; set; }
        public int? AnioConstruccion { get; set; }
        public string TenenciaVivienda { get; set; }
        public string QuienConstruyo { get; set; }
        public int NumeroPisos { get; set; }
        public int NumeroDormitorios { get; set; }

        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }
        public string Implantacion { get; set; }
        public string RelacionTerreno { get; set; }
        public bool TieneDren { get; set; }

        public decimal AreaTerreno { get; set; }
        public decimal AreaVivienda { get; set; }

        public bool TieneElectricidad { get; set; }
        public bool TieneAguaPotable { get; set; }
        public int NumeroBanios { get; set; }
        public bool BanioInterior { get; set; }
        public string TipoBanioEstado { get; set; }
        public string AguasServidas { get; set; }
        public string MaterialesPredominantes { get; set; }
        public string EstadoConservacionGeneral { get; set; }

        public decimal? EspesorParedesExterior { get; set; }
        public decimal? AlturaPisoTecho { get; set; }
        public bool TieneCieloRaso { get; set; }

        public string ObservacionesVivienda { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

