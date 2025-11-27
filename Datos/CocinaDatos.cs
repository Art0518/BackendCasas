using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class CocinaDatos
    {
        public cocina_caracteristicas Obtener(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.cocina_caracteristicas
                         .FirstOrDefault(x => x.id_propiedad == idPropiedad);
            }
        }
    }
}
