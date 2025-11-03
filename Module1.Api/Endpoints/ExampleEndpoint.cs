
using App.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Scalar.AspNetCore;

namespace Module1.Api.Endpoints
{
    public class ExampleEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/example", () => "Hello from ExampleEndpoint! V1")
                .MapToApiVersion(1);
        }
    }
}
