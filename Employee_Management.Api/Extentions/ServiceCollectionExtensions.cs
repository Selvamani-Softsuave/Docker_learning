using Employee_Management.Bussiness.Services.Implements;
using Employee_Management.Bussiness.Services.Interfaces;

namespace Employee_Management.Api.Extentions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyAppServices(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            return services;
        }
    }
}
