using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace App.Api.Extensions
{
    public static class ModuleExtensions
    {
        public static IServiceCollection AddModules(
            this IServiceCollection services,
            IConfiguration configuration,
            params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                var moduleTypes = assembly.GetTypes()
                    .Where(t => typeof(IModule).IsAssignableFrom(t)
                             && t is { IsInterface: false, IsAbstract: false });

                foreach (var type in moduleTypes)
                {
                    if (Activator.CreateInstance(type) is IModule module)
                    {
                        services.AddEndpoints(assembly);
                    }
                }
            }

            return services;
        }
    }
}
