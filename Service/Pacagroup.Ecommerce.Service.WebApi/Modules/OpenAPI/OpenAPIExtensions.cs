using k8s.KubeConfigModels;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.OpenAPI
{
    public static class OpenAPIExtensions
    {
        
        public static IServiceCollection AddOpenAPIDocumentation(this IServiceCollection services)
        {
            var versions = new[]
            {
                new { Name = "v1", Version = "1.0" },
                new { Name = "v2", Version = "2.0" },
                new { Name = "v3", Version = "3.0" }
            };

            foreach (var v in versions)
            {
                services.AddOpenApi(v.Name, options =>
                {
                   options.AddDocumentTransformer((document, context, ct) => //recibe el documento ya generado y nos permite modificarlo
                   {
                     document.Info = new OpenApiInfo()
                     {
                       Title = "Pacagroup Tecnhology Services API Market",
                       Version = v.Version,
                       Description = "ASP.NET CORE WEB API - Arquitectura limpia",
                       Contact = new OpenApiContact()
                       {
                           Name = "Douglas Lopez",
                           Email = "douglas@google.com",
                           Url = new Uri("https://pacagroup.com/contact")
                       },
                       License = new OpenApiLicense()
                       {
                           Name = "User under LICX",
                           Url = new Uri("https://pacagroup.com/license")
                       },
                       TermsOfService = new Uri("https://pacagroup.com/terms")
                     }; 

                    //Seguridad JWT
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes  ??= new Dictionary<string, IOpenApiSecurityScheme>();
                    document.Components.SecuritySchemes.Add("Bearer", new OpenApiSecurityScheme()
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "Ingrese el token JWT"
                    });

                    document.Security ??= new List<OpenApiSecurityRequirement>();
                    document.Security.Add(new OpenApiSecurityRequirement()
                    {
                       [new OpenApiSecuritySchemeReference("Bearer", document)] = [] 
                    });
                    
                    return Task.CompletedTask;

                   });
                });
            }

            return services;
        }


        public static WebApplication UseOpenAPIDocumentation(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.MapScalarApiReference(options =>
                {
                    options
                        .WithTitle("Pacagroup Ecommerce API")
                        .WithTheme(ScalarTheme.Moon)
                        .AddDocuments(new[] { "v1", "v2", "v3" } );
                }

                );
            }

            return app;
        }

    }
}