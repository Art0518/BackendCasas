using Datos;
using AccesoDatos;

namespace Logica
{
    public class EvaluacionLogica
    {
        private readonly EvaluacionEstructuralDatos datos = new EvaluacionEstructuralDatos();

        public evaluacion_estructural Obtener(int idPropiedad)
        {
            return datos.Obtener(idPropiedad);
        }
    }
}
