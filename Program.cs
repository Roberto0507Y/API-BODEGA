using Microsoft.EntityFrameworkCore;
using ApiBodegas.Data;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 🔧 CONFIGURACIÓN DE SERVICIOS
// -----------------------------------------------------------
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MySQL con Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 39))
    )
);

var app = builder.Build();

// -----------------------------------------------------------
// 🌐 CONFIGURACIÓN DEL PIPELINE
// -----------------------------------------------------------

// Habilitar Swagger siempre (en desarrollo y producción)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Bodegas v1");
    c.RoutePrefix = "swagger";
});

// Forzar uso de HTTPS redirección opcional (puedes comentarlo si no tienes HTTPS configurado)
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

// -----------------------------------------------------------
// 🧩 CREACIÓN DE BASE DE DATOS SI NO EXISTE
// -----------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// -----------------------------------------------------------
// 🚀 INICIO DEL SERVIDOR Y APERTURA AUTOMÁTICA DE SWAGGER
// -----------------------------------------------------------
app.Urls.Add("http://localhost:5000");

// Ejecutar la app
app.Start();

// Abrir navegador automáticamente
try
{
    var swaggerUrl = "http://localhost:5000/swagger";
    Process.Start(new ProcessStartInfo("cmd", $"/c start {swaggerUrl}") { CreateNoWindow = true });
    Console.WriteLine($"✅ Swagger disponible en: {swaggerUrl}");
}
catch (Exception ex)
{
    Console.WriteLine($"⚠️ No se pudo abrir automáticamente el navegador: {ex.Message}");
}

// Mantener la app ejecutándose
app.WaitForShutdown();
