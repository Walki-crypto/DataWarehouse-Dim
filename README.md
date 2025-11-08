# Desarrollo del Proceso ETL en .NET

Este proyecto implementa un proceso ETL (Extract, Transform, Load) utilizando .NET 8, diseñado con una arquitectura moderna y escalable.

## Estructura del Proyecto

El proyecto está organizado en dos componentes principales:

### ETL Worker Service
- `ETLWorkerService/`: Servicio principal que maneja el proceso ETL
  - `Extractors/`: Componentes para extracción de datos
    - `ApiExtractor.cs`: Extractor para fuentes REST API
    - `CsvExtractor.cs`: Extractor para archivos CSV
    - `DatabaseExtractor.cs`: Extractor para bases de datos SQL
  - `Interfaces/`: Definiciones de interfaces
  - `Models/`: Modelos de datos
  - `Services/`: Servicios de negocio
  - `Helpers/`: Utilidades y helpers

### Sales API
- `SalesAPI/`: API REST para acceder a los datos
  - `Controllers/`: Controladores de la API
  - `Models/`: Modelos de datos
  - `Services/`: Servicios de negocio
  - `Data/`: Contexto y configuración de base de datos

## Características

- ✅ Extracción de múltiples fuentes de datos
- ✅ Procesamiento asíncrono y paralelo
- ✅ Logging estructurado
- ✅ Configuración externa
- ✅ Arquitectura modular y escalable
- ✅ API REST para acceso a datos

## Requisitos

- .NET 8.0 SDK
- SQL Server
- Visual Studio 2022 o VS Code

## Configuración

1. Clonar el repositorio
2. Configurar la cadena de conexión en `appsettings.json`
3. Ejecutar las migraciones de base de datos
4. Iniciar el servicio

## Uso

### ETL Worker Service

```bash
cd ETLWorkerService
dotnet run
```

### Sales API

```bash
cd SalesAPI
dotnet run
```

## Documentación

Para más detalles, consultar:
- [Documentación Técnica](docs/documentacion.pdf)
- [Diagrama de Arquitectura](docs/arquitectura.png)

## Contribuir

1. Fork el proyecto
2. Crear una rama para tu característica (`git checkout -b feature/AmazingFeature`)
3. Commit de tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## Licencia

Este proyecto está licenciado bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.