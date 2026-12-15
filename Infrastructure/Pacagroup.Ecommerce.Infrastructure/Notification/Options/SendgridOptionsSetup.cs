using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Pacagroup.Ecommerce.Infrastructure.Notification.Options
{
    public class SendgridOptionsSetup : IConfigureOptions<SendgridOptions>
    {

        private const string CONFIGURATION_SECTION_SCHEMA = "Sendgrid";

        private readonly IConfiguration _configuration;

        public SendgridOptionsSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(SendgridOptions options)
        {
            _configuration.GetSection(CONFIGURATION_SECTION_SCHEMA).Bind(options);
        }
    }
}