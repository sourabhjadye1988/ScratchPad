using Microsoft.Extensions.DependencyInjection;
using Models;

namespace Utility
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services,
                                                            EnvironmentType environment,
                                                            string[] projects)
        {
            
            return services;
        }
    }
}