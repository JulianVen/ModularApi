using App.Core.Models;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace App.Api.Extensions
{
    public static class VersioningExtensions
    {
        public static VersionModel[] versions = new[]
        {
            new VersionModel { Version = 1, Tag = "Initial version" },
            new VersionModel { Version = 2, Tag = "New Features" },
        };

        public static IServiceCollection AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(versions.Min(o => o.Version));
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });

            return services;
        }

        public static IServiceCollection AddScalar(this IServiceCollection services)
        {

            foreach (var v in versions)
            {
                var version = $"v{v.Version}";
                var tag = $"V{v.Version} - {v.Tag}";

                services.Configure<ScalarOptions>(opt =>
                {
                    opt.AddDocument(version, tag);
                });

                services.AddOpenApi(version, options =>
                {
                    options.AddDocumentTransformer((document, context, ct) =>
                    {
                        var provider = context.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
                        var desc = provider.ApiVersionDescriptions.FirstOrDefault(d => d.GroupName == context.DocumentName);

                        document.Info = new OpenApiInfo
                        {
                            Title = "Modular Api",
                            Version = desc?.ApiVersion.ToString() ?? context.DocumentName,
                            Description = tag
                        };

                        return Task.CompletedTask;
                    });
                });
            }

            return services;
        }

        public static IApplicationBuilder ConfigureVersioning(this WebApplication app)
        {
            var setBuilder = app.NewApiVersionSet();

            foreach (var v in versions)
            {
                setBuilder = setBuilder.HasApiVersion(new ApiVersion(v.Version));
            }

            var apiVersionSet = setBuilder
                .ReportApiVersions()
                .Build();

            var group = app.MapGroup("/api/v{version:apiVersion}")
                .WithApiVersionSet(apiVersionSet);

            app.MapEndpoints(group);

            return app;
        }

        public static IApplicationBuilder ConfigureScalar(this WebApplication app)
        {
            app.MapOpenApi(); 
            app.MapScalarApiReference((options, context) =>
            {
                options
                    .WithFavicon("https://scalar.com/logo-light.svg")
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                    .AddPreferredSecuritySchemes("Bearer");
            });

            return app;
        }
    }
}
