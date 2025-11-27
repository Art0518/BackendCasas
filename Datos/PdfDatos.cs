using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class PdfDatos
    {
        public List<pdfs_generados> ListarPorPropiedad(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.pdfs_generados
                         .Where(x => x.id_propiedad == idPropiedad)
                         .OrderByDescending(x => x.fecha_generacion)
                         .ToList();
            }
        }

        public void Crear(pdfs_generados entidad)
        {
            using (var db = new db33449Entities())
            {
                db.pdfs_generados.Add(entidad);
                db.SaveChanges();
            }
        }
    }
}
