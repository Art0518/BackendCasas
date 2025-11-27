using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class ProvinciaDatos
    {
        public List<provincias> Listar()
        {
            using (var db = new db33449Entities())
            {
                return db.provincias.ToList();
            }
        }
    }
}
