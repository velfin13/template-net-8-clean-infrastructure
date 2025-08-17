using Microsoft.Extensions.DependencyInjection;

namespace Me.VelfinVelasquez.Common
{
      public static class DependencyInjectionService
    {
        public static IServiceCollection AddCommon(this IServiceCollection services)
        {
            return services;
        }
    }
}