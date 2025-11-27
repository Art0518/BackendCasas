using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class FachadaDatos
    {
        public List<fachadas> ListarPorPropiedad(int idProp)
        {
            using (var db = new db33449Entities())
            {
                return db.fachadas
                         .Where(f => f.id_propiedad == idProp)
                         .ToList();
            }
        }
    }
}
