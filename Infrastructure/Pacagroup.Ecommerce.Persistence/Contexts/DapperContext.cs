
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace Pacagroup.Ecommerce.Persistence.Contexts;

public class DapperContext
{

    private readonly IConfiguration _configuration;

    public DapperContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration
            .GetConnectionString("NorthwindConnection");

        return new SqlConnection(connectionString);
    }


}
