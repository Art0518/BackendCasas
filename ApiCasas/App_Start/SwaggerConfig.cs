using System.Web.Http;
using WebActivatorEx;
using ApiCasas;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace ApiCasas
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var config = GlobalConfiguration.Configuration;

            config
                .EnableSwagger(c =>
                {
                    // Versión y título que verás en Swagger
                    c.SingleApiVersion("v1", "API REST - ApiCasas");
                })
                .EnableSwaggerUi(c =>
                {
                    // Opcional: desactivar validador de esquema
                    c.DisableValidator();
                });
        }
    }
}
