using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.DTO
{
    public class ImagenDto
    {
        public int IdImagen { get; set; }
        public int IdPropiedad { get; set; }
        public string TipoImagen { get; set; }
        public string RutaArchivo { get; set; }
        public string Descripcion { get; set; }
        public int Orden { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
