using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class ComponenteLogica
    {
        private readonly ComponentesMaterialesDatos datos = new ComponentesMaterialesDatos();

        public List<componentes_materiales> Listar(int idPropiedad)
        {
            return datos.Listar(idPropiedad);
        }
    }
}
