using Microsoft.Extensions.DependencyInjection;

namespace Models
{
    public class Injectable : IInjectable
    {
        public string CustomTag { get; set; }
        public EnvironmentType[] Environment { get; set; }
        public ServiceLifetime Lifetime { get; set; }

        public Injectable(string customTag, EnvironmentType[] environment, ServiceLifetime lifetime = ServiceLifetime.Singleton)
        {
            CustomTag = customTag;
            Environment = environment;
            Lifetime = lifetime;
        }
    }
}