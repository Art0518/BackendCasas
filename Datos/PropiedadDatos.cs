using System.Collections.Generic;
using System.Linq;
using AccesoDatos;

namespace Datos
{
    public class PropiedadDatos
    {
        public List<propiedades> Listar()
        {
            using (var db = new db33449Entities())
            {
                return db.propiedades.ToList();
            }
        }

        public propiedades Obtener(int id)
        {
            using (var db = new db33449Entities())
            {
                return db.propiedades.Find(id);
            }
        }

        public void Crear(propiedades entidad)
        {
            using (var db = new db33449Entities())
            {
                db.propiedades.Add(entidad);
                db.SaveChanges();
            }
        }

        public void Editar(propiedades entidad)
        {
            using (var db = new db33449Entities())
            {
                db.Entry(entidad).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            using (var db = new db33449Entities())
            {
                var obj = db.propiedades.Find(id);
                if (obj != null)
                {
                    db.propiedades.Remove(obj);
                    db.SaveChanges();
                }
            }
        }
    }
}
