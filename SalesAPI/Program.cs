using Microsoft.EntityFrameworkCore;
using SalesAPI.Data;
using SalesAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Include XML comments (for DTOs/controllers) in Swagger UI
var xmlFile = System.IO.Path.ChangeExtension(System.Reflection.Assembly.GetExecutingAssembly().Location, ".xml");
if (System.IO.File.Exists(xmlFile))
{
    builder.Services.Configure<Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions>(opts =>
    {
        opts.IncludeXmlComments(xmlFile);
    });
}

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=DESKTOP-NKT04SF\\SQLEXPRESS;Database=SalesDB;Trusted_Connection=true;TrustServerCertificate=true;";

builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register services
builder.Services.AddScoped<CsvDataLoader>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Exponer Swagger UI también en entornos distintos a Development para facilitar
// pruebas locales con el ejecutable (puedes remover esto en producción si lo
// prefieres). Swagger sigue registrado en los servicios arriba.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

// Only enable HTTPS redirection when an HTTPS port is configured. This avoids the
// "Failed to determine the https port for redirect" warning when running without
// a configured HTTPS endpoint (for example in minimal container or custom hosting).
var httpsPort = Environment.GetEnvironmentVariable("ASPNETCORE_HTTPS_PORT");
if (!string.IsNullOrEmpty(httpsPort))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

// Ensure database is created and load data if empty
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    context.Database.EnsureCreated();
    
    // Load data from CSV if database is empty
    if (!context.Customers.Any())
    {
        logger.LogInformation("Database is empty. Loading data from CSV files...");
        var csvLoader = scope.ServiceProvider.GetRequiredService<CsvDataLoader>();
        
        // Try to find CSV files in parent directory
        var basePath = Directory.GetCurrentDirectory();
        var parentPath = Directory.GetParent(basePath)?.FullName;
        
        if (parentPath != null && System.IO.File.Exists(Path.Combine(parentPath, "customers.csv")))
        {
            basePath = parentPath;
        }
        
        try
        {
            csvLoader.LoadAllDataAsync(basePath).Wait();
            logger.LogInformation("Data loaded successfully from CSV files!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error loading data from CSV. You can load it manually via API endpoint.");
        }
    }
    else
    {
        logger.LogInformation($"Database already contains {context.Customers.Count()} customers.");
    }
}

app.Run();
