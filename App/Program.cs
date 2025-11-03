using App.Api.Extensions;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

Assembly[] modules = new[]
{
    typeof(Module1.Api.Module).Assembly,
    typeof(Module2.Api.Module).Assembly
};

builder.Services
    .AddVersioning()
    .AddScalar()
    .AddJwt(builder.Configuration)
    .AddModules(builder.Configuration, modules);

var app = builder.Build();

app.ConfigureVersioning();
app.ConfigureScalar();

app.UseHttpsRedirection();

app.Run();