using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Authentication
{
    public static class AuthenticationExtensions
    {   
        
        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            
            //JWT Configuration
            var jwtSettings = configuration.GetSection("Jwt");
            Console.Write(jwtSettings);

            //validamos el token que viene de las peticiones
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer( options =>
            {
                
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, //validar quién emitió el token
                    ValidateAudience = true, //valida para quién está dirigido el token
                    ValidateLifetime = true, //valida que el token no haya expirado
                    ValidateIssuerSigningKey = true, //valida la clave de la firma
                    ValidIssuer = jwtSettings["Issuer"], //emisor valido
                    ValidAudience = jwtSettings["Audience"], //audiencia configurada
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!)), //clave secreta
                    ClockSkew = TimeSpan.Zero //elimina la tolerancia
                };

            });


            return services;
        }

    }
}