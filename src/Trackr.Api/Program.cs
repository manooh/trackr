using System.Text.Json.Serialization;
using Trackr.Api.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddSingleton<IDeploymentRepository, InMemoryDeploymentRepository>();

var app = builder.Build();

app.MapControllers();

app.Run();
