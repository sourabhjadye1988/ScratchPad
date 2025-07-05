using Microsoft.Extensions.DependencyInjection;

namespace Models
{
    public interface IInjectable
    {
        public string CustomTag { get; set; }
        public EnvironmentType Environment { get; set; }
        public ServiceLifetime Lifetime { get; set; }
    }
}