using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class ComponentesMaterialesDatos
    {
        public List<componentes_materiales> Listar(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.componentes_materiales
                         .Where(x => x.id_propiedad == idPropiedad)
                         .ToList();
            }
        }
    }
}
