using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace App.Api.Extensions
{
    public static class ScalarExtensions
    {
        public static IServiceCollection AddScalarSS(this IServiceCollection services, List<ApiVersion> apiVersions)
        {
            foreach (var version in apiVersions)
            {
                services.Configure<ScalarOptions>(options => options.AddDocument($"v{version.MajorVersion}", $"v{version.MajorVersion}"));
                services.AddOpenApi($"v{version.MajorVersion}", options =>
                {
                    options.AddDocumentTransformer((document, context, ct) =>
                    {
                        var provider = context.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
                        var description = provider.ApiVersionDescriptions.FirstOrDefault(d => d.GroupName == context.DocumentName);

                        document.Info = new OpenApiInfo
                        {
                            Title = "Smart Management UI",
                            Version = description?.ApiVersion.ToString() ?? context.DocumentName,
                            Description = description?.IsDeprecated == true ? "This API version is deprecated." : null
                        };

                        return Task.CompletedTask;
                    });
                });
            }

            return services;
        }
        public static IApplicationBuilder ConfigureAddScalarSS(this WebApplication app)
        {
            app.MapOpenApi();
            app.MapScalarApiReference((options, context) =>
            {
                options
                    .WithFavicon("https://scalar.com/logo-light.svg")
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);

                options.AddPreferredSecuritySchemes("Bearer");
            });

            return app;
        }
    }
}
