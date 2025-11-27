using Datos;
using AccesoDatos;

namespace Logica
{
    public class CocinaLogica
    {
        private readonly CocinaDatos datos = new CocinaDatos();

        public cocina_caracteristicas Obtener(int idPropiedad)
        {
            return datos.Obtener(idPropiedad);
        }
    }
}
