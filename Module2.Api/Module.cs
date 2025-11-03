using App.Api;
using App.Api.Extensions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Module2.Api
{
    public class Module : IModule
    {
        public string Name => "Module2";    

        public string RoutePrefix => "/api/module2";

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
        }
    }
}
