using Datos;
using AccesoDatos;

namespace Logica
{
    public class ComparativoLogica
    {
        private readonly DatosComparativosDatos datos = new DatosComparativosDatos();

        public datos_comparativos Obtener(int idPropiedad)
        {
            return datos.Obtener(idPropiedad);
        }
    }
}
