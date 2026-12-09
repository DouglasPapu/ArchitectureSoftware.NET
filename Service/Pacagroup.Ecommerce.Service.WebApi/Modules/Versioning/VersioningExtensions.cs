using Asp.Versioning;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Versioning
{
    public static class VersioningExtensions
    {
        
        public static IServiceCollection AddVersioning(this IServiceCollection services)
        {

           services.AddApiVersioning(o =>
           {
               o.DefaultApiVersion = new ApiVersion(1, 0);
               o.AssumeDefaultVersionWhenUnspecified = true;
               o.ReportApiVersions = true;
               //o.ApiVersionReader = new QueryStringApiVersionReader("api-version"); SIRVE PARA MANDARLO POR EL QUERY EN CADA PETICIÓN ?=api-version=1.0
               //o.ApiVersionReader = new HeaderApiVersionReader("x-version"); //SIRVE PARA MANDARLO POR EL HEADER.
               o.ApiVersionReader = new UrlSegmentApiVersionReader();
           })
           .AddApiExplorer(options =>
           {
               options.GroupNameFormat = "'v'VVV";
               options.SubstituteApiVersionInUrl = true; //esto solo funciona si el ApiVersionReader es de tipo URLSegmentApiVersionReader.
           });

            return services;
        }

    }
}