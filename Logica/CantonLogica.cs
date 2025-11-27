using Datos;
using AccesoDatos;
using System.Collections.Generic;


namespace Logica
{
    public class CantonLogica
    {
        private readonly CantonDatos datos = new CantonDatos();

        public List<cantones> ListarPorProvincia(int idProvincia)
        {
            return datos.ListarPorProvincia(idProvincia);
        }
    }
}
