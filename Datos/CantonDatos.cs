using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class CantonDatos
    {
        public List<cantones> ListarPorProvincia(int idProvincia)
        {
            using (var db = new db33449Entities())
            {
                return db.cantones
                         .Where(x => x.id_provincia == idProvincia)
                         .ToList();
            }
        }
    }
}
