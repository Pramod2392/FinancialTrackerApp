using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerDataAccessLibrary
{
    public static class ServiceCollectionExtension
    {
        public static void AddDataAccessLibrary(this IServiceCollection services, string connectionString)
        {
            services.AddScoped<IFinancialTrackerDataAccessService, FinancialTrackerDataAccessService>();
            services.AddDbContext<FinancialTrackerDBContext>(options =>
                options.UseSqlServer(connectionString));
        }
    }
}
