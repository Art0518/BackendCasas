using System;
using System.Web.Http;
using Logica;
using Datos;
using AccesoDatos;

namespace ApiCasas.Controllers
{
    [RoutePrefix("api/propietarios")]
    public class PropietariosController : ApiController
    {
        private readonly PropietarioLogica logica = new PropietarioLogica();

        // ================================
        // LISTAR
        // ================================
        [HttpGet]
        [Route("")]
        public IHttpActionResult Listar()
        {
            try
            {
                return Ok(logica.Listar());
            }
            catch (Exception ex)
            {
                return BadRequest("ERROR: " + ex.Message +
                    " | INNER: " + (ex.InnerException?.Message ?? "SIN INNER") +
                    " | INNER2: " + (ex.InnerException?.InnerException?.Message ?? "SIN INNER2"));
            }
        }

        // ================================
        // OBTENER POR ID
        // ================================
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult Obtener(int id)
        {
            try
            {
                var result = logica.Obtener(id);
                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest("ERROR: " + ex.Message +
                    " | INNER: " + (ex.InnerException?.Message ?? "SIN INNER") +
                    " | INNER2: " + (ex.InnerException?.InnerException?.Message ?? "SIN INNER2"));
            }
        }

        // ================================
        // CREAR
        // ================================
        [HttpPost]
        [Route("")]
        public IHttpActionResult Crear([FromBody] propietarios entidad)
        {
            try
            {
                var mensaje = logica.Crear(entidad);
                return Ok(new { mensaje, id = entidad.id_propietario });
            }
            catch (Exception ex)
            {
                return BadRequest("ERROR: " + ex.Message +
                    " | INNER: " + (ex.InnerException?.Message ?? "SIN INNER") +
                    " | INNER2: " + (ex.InnerException?.InnerException?.Message ?? "SIN INNER2"));
            }
        }

        // ================================
        // EDITAR
        // ================================
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Editar(int id, [FromBody] propietarios entidad)
        {
            try
            {
                var actual = logica.Obtener(id);
                if (actual == null)
                    return NotFound();

                entidad.id_propietario = id;
                var mensaje = logica.Editar(entidad);

                return Ok(new { mensaje });
            }
            catch (Exception ex)
            {
                return BadRequest("ERROR: " + ex.Message +
                    " | INNER: " + (ex.InnerException?.Message ?? "SIN INNER") +
                    " | INNER2: " + (ex.InnerException?.InnerException?.Message ?? "SIN INNER2"));
            }
        }

        // ================================
        // ELIMINAR
        // ================================
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Eliminar(int id)
        {
            try
            {
                var existe = logica.Obtener(id);
                if (existe != null)
                {
                    var mensaje = logica.Eliminar(id);
                    return Ok(new { mensaje });
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest("ERROR: " + ex.Message +
                    " | INNER: " + (ex.InnerException?.Message ?? "SIN INNER") +
                    " | INNER2: " + (ex.InnerException?.InnerException?.Message ?? "SIN INNER2"));
            }
        }
    }
}
