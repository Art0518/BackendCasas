using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class ImagenDatos
    {
        public List<imagenes> ListarPorPropiedad(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.imagenes
                         .Where(x => x.id_propiedad == idPropiedad)
                         .OrderBy(x => x.orden)
                         .ToList();
            }
        }

        public void Crear(imagenes entidad)
        {
            using (var db = new db33449Entities())
            {
                db.imagenes.Add(entidad);
                db.SaveChanges();
            }
        }
    }
}
