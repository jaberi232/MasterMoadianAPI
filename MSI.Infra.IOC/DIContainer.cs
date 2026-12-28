using Microsoft.Extensions.DependencyInjection;
using MSI.Application.Interfaces;
using MSI.Application.Services;
using MSI.Domain.Interfaces;
using MSI.Infra.Data.SqlServer.Repositories;

namespace MSI.Infra.IOC
{
    public static class DIContainer
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            #region Repositories

            services.AddScoped<IWasRepository, WasRepository>();
            services.AddScoped<IPersonelHistoryRepository, PersonelHistoryRepository>();

            #endregion

            #region Services

            services.AddScoped<IPersonelHistoryService, PersonelHistoryService>();

            #endregion
        }
    }

}
