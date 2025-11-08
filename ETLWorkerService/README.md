# ETL Worker Service

Servicio Worker de .NET para procesos ETL (Extract, Transform, Load) con soporte para múltiples fuentes de datos.

## Características

- ✅ Extracción de datos desde múltiples fuentes (CSV, Base de Datos, API REST)
- ✅ Procesamiento paralelo para mejor rendimiento
- ✅ Guardado en área de staging (archivos JSON y base de datos)
- ✅ Configuración externa mediante `appsettings.json`
- ✅ Logging estructurado con ILogger
- ✅ Medición de rendimiento con Stopwatch
- ✅ Arquitectura modular y escalable

## Estructura del Proyecto

```
ETLWorkerService/
├── Services/               # Lógica de negocio
│   ├── ETLWorker.cs       # Proceso principal ETL
│   └── StagingService.cs  # Servicio de staging
├── Extractors/            # Extractores de datos
│   ├── CsvExtractor.cs
│   ├── DatabaseExtractor.cs
│   └── ApiExtractor.cs
├── Helpers/               # Servicios auxiliares
│   └── LoggerService.cs
├── Models/                # Modelos de datos
│   ├── DataModel.cs
│   ├── DataContext.cs
│   └── ETLConfiguration.cs
├── Interfaces/            # Interfaces
│   └── IExtractor.cs
└── Program.cs             # Entrada principal
```

## Configuración

Edita `appsettings.json` para configurar las fuentes de datos:

```json
{
  "ETLConfiguration": {
    "CsvSource": {
      "FilePath": "data/surveys.csv"
    },
    "DatabaseSource": {
      "ConnectionString": "Server=localhost;Database=ReviewsDB;..."
    },
    "ApiSource": {
      "BaseUrl": "https://api.example.com",
      "Endpoint": "/api/comments",
      "ApiKey": "your-api-key"
    },
    "Staging": {
      "OutputPath": "staging",
      "UseDatabaseStaging": false
    }
  }
}
```

## Uso

### Ejecutar el servicio

```bash
dotnet run
```

### Compilar

```bash
dotnet build
```

### Publicar

```bash
dotnet publish -c Release
```

## Requisitos

- .NET 9.0 SDK
- SQL Server (para DatabaseExtractor y staging opcional)

## Paquetes NuGet

- CsvHelper (33.1.0)
- Microsoft.EntityFrameworkCore (9.0.10)
- Microsoft.EntityFrameworkCore.SqlServer (9.0.10)
- Microsoft.Extensions.Http (9.0.10)
- Microsoft.Extensions.Hosting (9.0.10)

## Arquitectura

Ver [DOCUMENTACION_TECNICA.md](./DOCUMENTACION_TECNICA.md) para diagramas y justificaciones técnicas.

## Logging

Los logs se registran en la consola y pueden configurarse para escribir en archivos o base de datos mediante proveedores de logging de .NET.

## Seguridad

⚠️ **Importante**: No commitees `appsettings.json` con credenciales reales. Usa:
- User Secrets para desarrollo local
- Azure Key Vault o similar para producción
- Variables de entorno para CI/CD

## Licencia

Este proyecto es parte de una práctica académica.

