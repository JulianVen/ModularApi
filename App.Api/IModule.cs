using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Api
{
    public interface IModule
    {
        string Name { get; }
        string RoutePrefix { get; }
        void RegisterServices(IServiceCollection services, IConfiguration configuration);
    }
}
