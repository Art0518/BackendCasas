using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class PropiedadLogica
    {
        private readonly PropiedadDatos datos = new PropiedadDatos();

        public List<propiedades> Listar()
        {
            return datos.Listar();
        }

        public propiedades Obtener(int id)
        {
            return datos.Obtener(id);
        }

        public string Crear(propiedades entidad)
        {
            if (entidad.numero_usuarios <= 0)
                return "Debe registrar el número de usuarios.";

            if (entidad.area_vivienda <= 0 || entidad.area_terreno <= 0)
                return "Las áreas deben ser mayores a 0.";

            datos.Crear(entidad);
            return "Propiedad registrada correctamente.";
        }

        public string Editar(propiedades entidad)
        {
            datos.Editar(entidad);
            return "Propiedad editada correctamente.";
        }

        public string Eliminar(int id)
        {
            datos.Eliminar(id);
            return "Propiedad eliminada.";
        }
    }
}
