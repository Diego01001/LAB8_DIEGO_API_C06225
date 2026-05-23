using LAB8_DIEGO_API_C06225.Data;
using LAB8_DIEGO_API_C06225.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ContactosDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContactosConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("PermitirAngular");
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ContactosDbContext>();
    context.Database.EnsureCreated();

    if (!context.Persona.Any())
    {
        context.Persona.AddRange(
            new Persona { Nombre = "Diego", NumeroTelefonico = "8888-8888" },
            new Persona { Nombre = "María", NumeroTelefonico = "7777-7777" },
            new Persona { Nombre = "Carlos", NumeroTelefonico = "6666-6666" }
        );

        context.SaveChanges();
    }
}

app.Run();
