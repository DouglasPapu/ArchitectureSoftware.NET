using System.Net;
using System.Text.Json;
using Pacagroup.Ecommerce.Application.UseCases.Common.Exceptions;
using Pacagroup.Ecommerce.Transversal.Common;


namespace Pacagroup.Ecommerce.Service.WebApi.Modules.GlobalException
{
    public class GlobalExceptionHandler : IMiddleware
    {

        private ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }


        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context); //en caso de que todo salga bien, continúe la ejecución
            }
            catch (ValidationExceptionCustom ex)
            {
                context.Response.ContentType = "application/json";
                await JsonSerializer.SerializeAsync(context.Response.Body, new Response<Object> { Message = "Errores de validación", Errors = ex.Errors });

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int) HttpStatusCode.InternalServerError;

                _logger.LogError($"Exception Details: { message } ");

                var response = new Response<Object>()
                {
                    Message = message

                };

                await JsonSerializer.SerializeAsync(context.Response.Body, response);
            }
        }
    }
}