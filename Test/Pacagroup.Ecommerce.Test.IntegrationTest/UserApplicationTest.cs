
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Pacagroup.Ecommerce.Test.IntegrationTest;

[TestClass]
public sealed class UserApplicationTest
{

    private static IConfiguration _configuration;
    private static IServiceScopeFactory _scopeFactory;



    public static void Initialize(TestContext _)
    {
        
    }

    [TestMethod]
    public void Initialize()
    {
    }
}
