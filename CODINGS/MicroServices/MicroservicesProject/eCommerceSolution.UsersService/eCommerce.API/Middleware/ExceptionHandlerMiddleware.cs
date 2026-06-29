using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace eCommerce.API.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                this._logger.LogError($"{ex.GetType().ToString()}:{ex.Message}");
               
                if(ex.InnerException != null)
                {
                    this._logger.LogError($"{ex.InnerException.GetType().ToString()}:{ex.InnerException.Message}");
                }

                httpContext.Response.StatusCode = 500;
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    Message = ex.Message,
                    Statuscode = 500
                });

            }

             
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class ExceptiomHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptiomHandlerMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlerMiddleware>();
        }
    }
}
