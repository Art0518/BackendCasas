using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class EvaluacionEstructuralDatos
    {
        public evaluacion_estructural Obtener(int idPropiedad)
        {
            using (var db = new db33449Entities())
            {
                return db.evaluacion_estructural
                         .FirstOrDefault(x => x.id_propiedad == idPropiedad);
            }
        }
    }
}
