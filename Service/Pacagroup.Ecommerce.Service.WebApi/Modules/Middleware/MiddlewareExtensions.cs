using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pacagroup.Ecommerce.Service.WebApi.Modules.GlobalException;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Middleware
{
    public static class MiddlewareExtensions
    {
        
        public static IApplicationBuilder AddMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<GlobalExceptionHandler>();

            return app;
        }

    }
}