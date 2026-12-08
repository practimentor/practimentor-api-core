var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

// Permite que el frontend (local o desplegado en Vercel) consulte la API desde el navegador
builder.Services.AddCors(opciones =>
    opciones.AddDefaultPolicy(politica => politica
        .SetIsOriginAllowed(origen =>
            Uri.TryCreate(origen, UriKind.Absolute, out var uri) &&
            (uri.Host == "localhost" ||
             (uri.Host.StartsWith("practimentor-web") && uri.Host.EndsWith(".vercel.app"))))
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();


app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

public partial class Program { }
