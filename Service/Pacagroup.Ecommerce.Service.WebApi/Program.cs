using Pacagroup.Ecommerce.Infrastructure.Repository;
using Pacagroup.Ecommerce.Application.UseCases;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Swagger;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Authentication;
using Serilog;
using Pacagroup.Ecommerce.Transversal.Logging;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Versioning;
using Asp.Versioning.ApiExplorer;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Watch;
using WatchDog;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Redis;
using Pacagroup.Ecommerce.Service.WebApi.Modules.RateLimiter;
using System.Text.Json.Serialization;
using Pacagroup.Ecommerce.Infrastructure;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Middleware;
using Pacagroup.Ecommerce.Service.WebApi.Modules.Injection;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    var enumConverter = new JsonStringEnumConverter();
    opts.JsonSerializerOptions.Converters.Add(enumConverter);
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var myPolicy = "policyApiEcommerce";

builder.Services.AddCors(options => 
            options.AddPolicy(
                myPolicy, 
                cors => 
                cors.WithOrigins(builder.Configuration["Config:OriginCors"] ?? throw new InvalidOperationException("Origins Cors aren't configured"))
                .AllowAnyHeader()
                .AllowAnyMethod()
));

//builder.Services.AddDomainServices();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddInfrastructureServices();
builder.Services.AddApplicationServices();
builder.Services.AddTransversalServices(builder.Configuration);
builder.Services.AddInjectionAPI();

builder.Host.UseSerilog(); //para  que reemplace el de por defecto

builder.Services.AddAuth(builder.Configuration);
builder.Services.AddVersioning();
builder.Services.AddSwagger();

//builder.Services.AddHealthCheck(builder.Configuration);
builder.Services.AddWatchDog(builder.Configuration);
builder.Services.AddRedisCache(builder.Configuration);
builder.Services.AddRateLimiting(builder.Configuration);

// sirve para buscar que tipo de DI está configurado en una interface

// var descriptor = builder.Services
//     .FirstOrDefault(x =>
//         x.ServiceType == typeof(IApiVersionDescriptionProvider));

// Console.WriteLine(descriptor?.Lifetime);
// Console.WriteLine(descriptor?.ImplementationType);


// var registrations = builder.Services
//     .Where(x =>
//         x.ServiceType == typeof(IApiVersionDescriptionProvider));

// foreach (var registration in registrations)
// {
//     Console.WriteLine(registration.Lifetime);
//     Console.WriteLine(registration.ImplementationType);
// }


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    var provider = app.Services
        .GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwagger(); //middleware: crea el documento json con las especificaciones del API
    app.UseSwaggerUI(c =>
    {
      //  c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        var provider = app.Services
        .GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (var description in provider.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant()
            );
        }

        c.RoutePrefix = "swagger";
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.ShowExtensions();
    });

    app.UseReDoc(options =>
    {

        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.DocumentTitle = "Pacagroup Technology Services API Market";
            options.SpecUrl = $"/swagger/{description.GroupName}/swagger.json";
        }
        
    });
    //app.MapOpenApi();
}


app.UseWatchDogExceptionLogger();
app.UseCors(myPolicy);

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

//siempre va antes de authorization, porque primero se debe autenticar y luego autorizar.
app.UseAuthentication(); //agrega el middleware de autenticación al pipeline de la aplicación. su función es procesar los token de las peticiones entrantes

app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();
app.MapHealthChecksUI();
// app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
// {
//     Predicate = _ => true,
//     ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
// });

app.AddMiddleware();

try
{
    app.UseWatchDog(conf =>
    {
        conf.WatchPageUsername = builder.Configuration["WatchDog:WatchPageUsername"];
        conf.WatchPagePassword = builder.Configuration["WatchDog:WatchPagePassword"];
        
    });
    Log.Information("Starting Pacagroup.Ecommerce API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
