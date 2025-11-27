using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class FachadaLogica
    {
        private readonly FachadaDatos datos = new FachadaDatos();

        public List<fachadas> ListarPorPropiedad(int idPropiedad)
        {
            return datos.ListarPorPropiedad(idPropiedad);
        }
    }
}
