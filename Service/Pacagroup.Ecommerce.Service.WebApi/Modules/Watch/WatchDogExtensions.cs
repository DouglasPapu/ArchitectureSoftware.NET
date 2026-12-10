using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WatchDog;


namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Watch
{
    public static class WatchDogExtensions
    {
        

        public static IServiceCollection AddWatchDog(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddWatchDogServices(opt =>
            {
                opt.SetExternalDbConnString = configuration.GetConnectionString("NorthwindConnection");
                opt.DbDriverOption = WatchDog.src.Enums.WatchDogDbDriverEnum.MSSQL;
                opt.IsAutoClear = true;
                opt.ClearTimeSchedule = WatchDog.src.Enums.WatchDogAutoClearScheduleEnum.Monthly;
            });

            return services;
        }
    }
}