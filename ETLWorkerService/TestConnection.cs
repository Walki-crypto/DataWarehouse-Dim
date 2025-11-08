using ETLWorkerService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ETLWorkerService;

public class TestConnection
{
    public static async Task TestDatabaseConnectionAsync()
    {
        try
        {
            // Cargar configuración
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetSection("ETLConfiguration:DatabaseSource:ConnectionString").Value;
            
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("❌ Error: Connection string no encontrada en appsettings.json");
                return;
            }

            Console.WriteLine("🔌 Probando conexión a la base de datos...");
            Console.WriteLine($"📍 Servidor: {ExtractServerName(connectionString)}");
            Console.WriteLine($"📊 Base de datos: {ExtractDatabaseName(connectionString)}");
            Console.WriteLine();

            // Probar conexión
            using (var context = new DataContext(connectionString))
            {
                // Intentar conectar
                var canConnect = await context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    Console.WriteLine("✅ Conexión exitosa a la base de datos!");
                    Console.WriteLine();

                    // Verificar si la tabla existe (información para debugging)
                    try
                    {
                        await context.Database.ExecuteSqlRawAsync(
                            "SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'DataModels'");
                    }
                    catch
                    {
                        // Ignorar si hay error, lo verificaremos después
                    }

                    try
                    {
                        var count = await context.DataModels.CountAsync();
                        Console.WriteLine($"📈 Registros encontrados en DataModels: {count}");
                        
                        if (count > 0)
                        {
                            Console.WriteLine();
                            Console.WriteLine("📋 Primeros registros:");
                            var samples = await context.DataModels.Take(5).ToListAsync();
                            foreach (var item in samples)
                            {
                                Console.WriteLine($"   - ID: {item.Id}, Name: {item.Name}, Value: {item.Value}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️  La tabla 'DataModels' no existe o hay un error.");
                        Console.WriteLine($"   Mensaje: {ex.Message}");
                        Console.WriteLine();
                        Console.WriteLine("💡 Sugerencia: Necesitas crear la tabla DataModels en tu base de datos.");
                        Console.WriteLine("   Ejecuta el script SQL en: Scripts/CreateDataModelsTable.sql");
                        Console.WriteLine("   O ejecuta este comando SQL:");
                        Console.WriteLine();
                        PrintCreateTableScript();
                    }

                    // Mostrar información de la base de datos
                    var dbName = context.Database.GetDbConnection().Database;
                    var serverName = context.Database.GetDbConnection().DataSource;
                    Console.WriteLine();
                    Console.WriteLine($"📋 Información de conexión:");
                    Console.WriteLine($"   Servidor: {serverName}");
                    Console.WriteLine($"   Base de datos: {dbName}");
                }
                else
                {
                    Console.WriteLine("❌ No se pudo conectar a la base de datos.");
                    Console.WriteLine("   Verifica:");
                    Console.WriteLine("   - Que SQL Server esté ejecutándose");
                    Console.WriteLine("   - Que la base de datos 'Citeru' exista");
                    Console.WriteLine("   - Que tengas permisos de acceso");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al probar la conexión:");
            Console.WriteLine($"   {ex.Message}");
            Console.WriteLine();
            Console.WriteLine("Detalles técnicos:");
            Console.WriteLine(ex.ToString());
        }
    }

    private static string ExtractServerName(string connectionString)
    {
        var serverMatch = System.Text.RegularExpressions.Regex.Match(connectionString, @"Server=([^;]+)");
        return serverMatch.Success ? serverMatch.Groups[1].Value : "No especificado";
    }

    private static string ExtractDatabaseName(string connectionString)
    {
        var dbMatch = System.Text.RegularExpressions.Regex.Match(connectionString, @"Database=([^;]+)");
        return dbMatch.Success ? dbMatch.Groups[1].Value : "No especificado";
    }

    private static void PrintCreateTableScript()
    {
        Console.WriteLine(@"
CREATE TABLE DataModels (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Value NVARCHAR(MAX) NULL
);
");
    }
}

