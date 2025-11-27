using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class ComunidadLogica
    {
        private readonly ComunidadDatos datos = new ComunidadDatos();

        public List<comunidades> ListarPorParroquia(int idParroquia)
        {
            return datos.ListarPorParroquia(idParroquia);
        }
    }
}
