using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class PdfLogica
    {
        private readonly PdfDatos datos = new PdfDatos();

        public List<pdfs_generados> ListarPorPropiedad(int idPropiedad)
        {
            return datos.ListarPorPropiedad(idPropiedad);
        }

        public string Crear(pdfs_generados entidad)
        {
            if (string.IsNullOrEmpty(entidad.ruta_archivo))
                return "La ruta del PDF es obligatoria.";

            datos.Crear(entidad);
            return "PDF registrado correctamente.";
        }
    }
}
