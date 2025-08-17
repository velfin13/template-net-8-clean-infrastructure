using Microsoft.Extensions.DependencyInjection;

namespace Me.VelfinVelasquez.Application
{
public static class DependencyInjectionService
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services;
        }
    }
}
