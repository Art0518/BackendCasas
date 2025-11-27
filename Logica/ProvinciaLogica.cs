using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class ProvinciaLogica
    {
        private readonly ProvinciaDatos datos = new ProvinciaDatos();

        public List<provincias> Listar()
        {
            return datos.Listar();
        }
    }
}
