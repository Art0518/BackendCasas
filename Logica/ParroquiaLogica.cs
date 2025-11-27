using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class ParroquiaLogica
    {
        private readonly ParroquiaDatos datos = new ParroquiaDatos();

        public List<parroquias> ListarPorCanton(int idCanton)
        {
            return datos.ListarPorCanton(idCanton);
        }
    }
}
