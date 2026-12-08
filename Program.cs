var builder = WebApplication.CreateBuilder(args);

//add services to the container.

//learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

//permite que el frontend (local o desplegado en Vercel) consulte la API desde el navegador
builder.Services.AddCors(opciones =>
    opciones.AddDefaultPolicy(politica => politica
        .SetIsOriginAllowed(origen =>
            origen.StartsWith("http://localhost") ||
            new Uri(origen).Host.EndsWith(".vercel.app"))
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

//configure the HTTP request pipeline.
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