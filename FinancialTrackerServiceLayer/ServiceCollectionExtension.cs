using FinancialTrackerDataAccessLibrary;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer
{
    public static class ServiceCollectionExtension
    {
        public static void AddFinancialTrackerServiceLayerServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddScoped<IFinancialTrackerService, FinancialTrackerService>();
            serviceCollection.AddDataAccessLibrary(configuration.GetSection("DBConnectionString")?.Value?.ToString());
        }
    }
}
