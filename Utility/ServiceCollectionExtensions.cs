using Microsoft.Extensions.DependencyInjection;
using Models;
using System;
using System.Linq;
using System.Reflection;

namespace Utility
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services,
                                                            EnvironmentType environment,
                                                            string[] projects)
        {
            //Injecting each project with tags
            foreach (string projUrl in projects)
            {
                // Load the assembly from the project URL
                string baseUrl = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, projUrl+".dll");
                Console.WriteLine($"Loading assembly from: {baseUrl}");
                if (!File.Exists(baseUrl))
                {
                    Console.WriteLine($"Assembly not found at {baseUrl}");
                    continue;
                }
                Assembly assembly = Assembly.LoadFrom(baseUrl);

                // Find interfaces with InjectableAttribute
                var injectableInterfaces = assembly.GetTypes()
                    .Where(t => t.IsInterface && t.GetCustomAttribute(typeof(IInjectable)) != null);

                foreach (var iface in injectableInterfaces)
                {
                    // You can register the interface here as needed
                    var implementations = assembly.GetTypes()
                        .Where(t => iface.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                    bool found = false;
                    foreach (var item in implementations)
                    {
                        Injectable injectableAttribute = item.GetCustomAttribute(typeof(Injectable)) as Injectable;
                        if (injectableAttribute != null && injectableAttribute.Environment.Contains(environment))
                        {
                            // Register the implementation with the interface based on lifetime
                            Console.WriteLine($"{injectableAttribute.CustomTag} Registered.");
                            switch (injectableAttribute.Lifetime)
                            {
                                case ServiceLifetime.Singleton:
                                    services.AddSingleton(iface, item);
                                    break;
                                case ServiceLifetime.Scoped:
                                    services.AddScoped(iface, item);
                                    break;
                                case ServiceLifetime.Transient:
                                    services.AddTransient(iface, item);
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                            found = true;
                        }
                    }
                    // If no implementation found, log a message
                    if (!found)
                        Console.WriteLine($"No implementation found for {iface.Name} in {projUrl} for environment {environment}");
                }
            }
            return services;
        }
    }
}