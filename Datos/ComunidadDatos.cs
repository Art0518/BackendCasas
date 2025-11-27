using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class ComunidadDatos
    {
        public List<comunidades> ListarPorParroquia(int idParroquia)
        {
            using (var db = new db33449Entities())
            {
                return db.comunidades
                         .Where(x => x.id_parroquia == idParroquia)
                         .ToList();
            }
        }
    }
}
