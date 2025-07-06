using Microsoft.Extensions.DependencyInjection;

namespace Models
{
    public class IInjectable : Attribute
    {
        public string CustomTag { get; set; }
        public EnvironmentType[] Environment { get; set; }
        public ServiceLifetime Lifetime { get; set; }
    }
}