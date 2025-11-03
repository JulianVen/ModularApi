using Microsoft.AspNetCore.Routing;

namespace App.Api
{
    public interface IEndpoint
    {
        void MapEndpoint(IEndpointRouteBuilder app);
    }
}
