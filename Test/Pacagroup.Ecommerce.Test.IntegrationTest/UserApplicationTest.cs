
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;

namespace Pacagroup.Ecommerce.Test.IntegrationTest;

[TestClass]
public sealed class UserApplicationTest
{

    private static WebApplicationFactory<Program> _factory = null;
    private static IServiceScopeFactory _scopeFactory = null;


    [ClassInitialize]
    public static void Initialize(TestContext _)
    {
        _factory = new CustomWebApplicationFactory();
        _scopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
    }

    [TestMethod]
    public async Task Authenticate_CuandoNoSeEnvianParametros_RetornarMensajeErrorValidacion()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetService<IAuthApplication>();

        //Arrange
        var userName = string.Empty;
        var password = string.Empty;
        var expected = "Errores de Validación";
        var dto = new SignInDTO
        {
            Email = userName,
            Password = password
        };

        //Act
        var result = await context!.SignInAsync(dto);
        var actual = result.Message;

        //Assert
        Assert.AreEqual(expected, actual);

    }
}
