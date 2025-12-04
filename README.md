# ETL Worker Service - Data Warehouse de Ventas

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

Sistema ETL (Extract, Transform, Load) desarrollado en .NET 9.0 para cargar dimensiones de un Data Warehouse desde archivos CSV a SQL Server.

## 📋 Descripción

ETLWorkerService es un servicio de procesamiento de datos que extrae información de archivos CSV, transforma los datos al modelo dimensional del Data Warehouse, y los carga en SQL Server. El proyecto implementa las mejores prácticas de arquitectura limpia y procesamiento ETL.

### Características Principales

- ✅ Extracción de datos desde archivos CSV
- ✅ Transformación a modelo dimensional
- ✅ Carga en SQL Server usando Entity Framework Core
- ✅ Procesamiento paralelo de múltiples fuentes
- ✅ Logging completo del proceso
- ✅ Staging de datos para auditoría
- ✅ Arquitectura extensible y modular

## 🏗️ Arquitectura

```
ETLWorkerService/
├── Extractors/           # Extractores de datos
│   ├── CustomerExtractor.cs
│   ├── ProductExtractor.cs
│   ├── ApiExtractor.cs
│   └── DatabaseExtractor.cs
├── Models/              # Modelos de datos
│   ├── CustomerCsvModel.cs
│   ├── ProductCsvModel.cs
│   ├── SalesModels.cs (Dimensiones)
│   └── SalesDataContext.cs
├── Services/            # Servicios ETL
│   ├── ETLWorker.cs
│   └── StagingService.cs
└── Scripts/             # Scripts SQL
    └── CreateDWSales.sql
```

## 🗄️ Base de Datos

El proyecto crea y gestiona la base de datos `DW_Sales` con las siguientes tablas:

### DimCustomer (Dimensión de Clientes)
- **Registros Cargados**: 10,000
- **Fuente**: customers.csv
- **Campos**: CustomerID, FirstName, LastName, Email, Phone, City, Country, etc.

### DimProduct (Dimensión de Productos)
- **Registros Cargados**: 2,000
- **Fuente**: products.csv
- **Campos**: ProductID, Name, Category, Price, Status, etc.

### FactSales (Tabla de Hechos)
- **Estado**: Pendiente de implementación
- **Fuentes**: orders.csv, order_details.csv

## 🚀 Inicio Rápido

### Prerequisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- Archivos CSV de datos (customers.csv, products.csv)

### Instalación

1. Clonar el repositorio:
```bash
git clone https://github.com/Walki-crypto/DataWarehouse-Dim.git
cd DataWarehouse-Dim
```

2. Restaurar dependencias:
```bash
cd ETLWorkerService
dotnet restore
```

3. Configurar la cadena de conexión en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DataWarehouse": "Server=TU_SERVIDOR\\SQLEXPRESS;Database=DW_Sales;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

4. Crear la base de datos:
```bash
sqlcmd -S TU_SERVIDOR\SQLEXPRESS -i ETLWorkerService/Scripts/CreateDWSales.sql
```

5. Ejecutar el ETL:
```bash
dotnet run
```

## 📊 Verificación de Datos

Consultas para verificar la carga:

```sql
-- Total de clientes
SELECT COUNT(*) FROM DW_Sales.dbo.DimCustomer;

-- Total de productos
SELECT COUNT(*) FROM DW_Sales.dbo.DimProduct;

-- Muestra de clientes
SELECT TOP 10 * FROM DW_Sales.dbo.DimCustomer;

-- Muestra de productos
SELECT TOP 10 * FROM DW_Sales.dbo.DimProduct;
```

## 🛠️ Tecnologías

- **.NET 9.0** - Framework principal
- **C#** - Lenguaje de programación
- **Entity Framework Core 9.0** - ORM
- **SQL Server Express** - Base de datos
- **CsvHelper 33.1.0** - Procesamiento de CSV
- **Serilog** - Logging

## 📖 Documentación

Para documentación detallada del proceso ETL, consulte:
- [Informe Completo del Proceso ETL](docs/Informe_ETL.md)
- [Walkthrough Técnico](docs/walkthrough.md)

## 🔄 Flujo del Proceso ETL

```mermaid
graph TB
    A[CSV Files] -->|Extract| B[Extractors]
    B -->|Raw Data| C[ETL Worker]
    C -->|Transform| D[Models]
    D -->|Load| E[(SQL Server DW_Sales)]
    C -->|Staging| F[File System]
```

## 📈 Resultados

| Dimensión | Registros | Tiempo de Carga |
|-----------|-----------|-----------------|
| DimCustomer | 10,000 | ~245 ms |
| DimProduct | 2,000 | ~187 ms |
| **Total** | **12,000** | **~4.5 segundos** |

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## 👤 Autor

**Walki-Crypto**

- GitHub: [@Walki-crypto](https://github.com/Walki-crypto)
- Proyecto: [DataWarehouse-Dim](https://github.com/Walki-crypto/DataWarehouse-Dim)

## 🙏 Agradecimientos

- Equipo de desarrollo .NET
- Comunidad de Entity Framework Core
- Contribuidores del proyecto CsvHelper

---

**📌 Nota**: Este proyecto es parte de un sistema de Data Warehouse para análisis de ventas.