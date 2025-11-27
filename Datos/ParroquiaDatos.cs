using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class ParroquiaDatos
    {
        public List<parroquias> ListarPorCanton(int idCanton)
        {
            using (var db = new db33449Entities())
            {
                return db.parroquias
                         .Where(x => x.id_canton == idCanton)
                         .ToList();
            }
        }
    }
}
