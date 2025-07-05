using Microsoft.Extensions.DependencyInjection;

namespace Models
{
    public class InjectableAttribute : Attribute, IInjectable
    {
        public string CustomTag { get; set; }
        public EnvironmentType Environment { get; set; }
        public ServiceLifetime Lifetime { get; set; }

        public InjectableAttribute(string customTag, EnvironmentType environment = EnvironmentType.Development, ServiceLifetime lifetime = ServiceLifetime.Transient)
        {
            CustomTag = customTag;
            Environment = environment;
            Lifetime = lifetime;
        }
    }
}