using App.Api;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Module1.Api
{
    public class Module : IModule
    {
        public string Name => "Module1";

        public string RoutePrefix => "/api/module1";

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
        }
    }
}
