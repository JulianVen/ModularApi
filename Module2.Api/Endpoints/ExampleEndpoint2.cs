using App.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Module2.Api.Endpoints
{
    public class ExampleEndpoint2 : IEndpoint
    {
         public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/example2", () => "Hello from ExampleEndpoint2")
                .MapToApiVersion(2)
                .RequireAuthorization();
        }
    }
}
