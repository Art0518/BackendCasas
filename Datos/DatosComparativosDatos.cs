using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class DatosComparativosDatos
    {
        public datos_comparativos Obtener(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.datos_comparativos
                         .FirstOrDefault(x => x.id_propiedad == idPropiedad);
            }
        }
    }
}
