using Datos;
using AccesoDatos;
using System.Collections.Generic;

namespace Logica
{
    public class PropietarioLogica
    {
        private readonly PropietarioDatos datos = new PropietarioDatos();

        public List<propietarios> Listar()
        {
            return datos.Listar();
        }

        public propietarios Obtener(int id)
        {
            return datos.Obtener(id);
        }

        public string Crear(propietarios entidad)
        {
            if (string.IsNullOrEmpty(entidad.cedula) || entidad.cedula.Length < 10)
                return "La cédula es inválida.";

            datos.Crear(entidad);
            return "Propietario registrado correctamente.";
        }

        public string Editar(propietarios entidad)
        {
            datos.Editar(entidad);
            return "Propietario actualizado correctamente.";
        }

        public string Eliminar(int id)
        {
            datos.Eliminar(id);
            return "Propietario eliminado.";
        }
    }
}
