using MigraGI.Application;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Registramos los controladores agregando únicamente el convertidor básico de strings a enums
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Inyección de dependencias de nuestro servicio
builder.Services.AddScoped<IEndosoService, EndosoService>();

var app = builder.Build();

app.MapControllers();

app.Run();