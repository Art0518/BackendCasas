using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class PropietarioDatos
    {
        public List<propietarios> Listar()
        {
            using (var db = new db33449Entities())
            {
                return db.propietarios.ToList();
            }
        }

        public propietarios Obtener(int id)
        {
            using (var db = new db33449Entities())
            {
                return db.propietarios.Find(id);
            }
        }

        public void Crear(propietarios entidad)
        {
            using (var db = new db33449Entities())
            {
                // Guardar temporalmente las propiedades que vienen del JSON
                var listaPropiedades = entidad.propiedades?.ToList();

                // Romper relación circular antes de agregar al contexto
                entidad.propiedades = null;

                // Guardar propietario primero
                db.propietarios.Add(entidad);
                db.SaveChanges();

                // Insertar cada propiedad del propietario
                if (listaPropiedades != null)
                {
                    foreach (var p in listaPropiedades)
                    {
                        p.id_propietario = entidad.id_propietario;
                        p.propietarios = null; // <-- CLAVE
                        db.propiedades.Add(p);
                    }

                    db.SaveChanges();
                }
            }
        }


        public void Editar(propietarios entidad)
        {
            using (var db = new db33449Entities())
            {
                // Obtener el propietario real de la BD
                var actual = db.propietarios.Find(entidad.id_propietario);

                if (actual == null)
                    return;

                // Actualizar campos básicos
                actual.cedula = entidad.cedula;
                actual.nombres = entidad.nombres;
                actual.apellidos = entidad.apellidos;
                actual.fecha_nacimiento = entidad.fecha_nacimiento;

                db.SaveChanges();
            }
        }


        public void Eliminar(int id)
        {
            using (var db = new db33449Entities())
            {
                var obj = db.propietarios.Find(id);
                if (obj != null)
                {
                    db.propietarios.Remove(obj);
                    db.SaveChanges();
                }
            }
        }
    }
}
