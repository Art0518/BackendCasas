using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class ImagenLogica
    {
        private readonly ImagenDatos datos = new ImagenDatos();

        public List<imagenes> ListarPorPropiedad(int idPropiedad)
        {
            return datos.ListarPorPropiedad(idPropiedad);
        }

        public string Crear(imagenes entidad)
        {
            if (string.IsNullOrEmpty(entidad.ruta_archivo))
                return "La ruta del archivo no puede estar vacía.";

            datos.Crear(entidad);
            return "Imagen registrada.";
        }
    }
}
