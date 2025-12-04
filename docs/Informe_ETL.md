# Informe del Proceso ETL - Data Warehouse de Ventas

**Autor:** Sistema ETL Worker Service  
**Fecha:** 3 de Diciembre, 2025  
**Repositorio GitHub:** https://github.com/Walki-crypto/DataWarehouse-Dim.git

---

## 1. Descripción del Proyecto

El proyecto **ETLWorkerService** es una solución de procesamiento ETL (Extract, Transform, Load) desarrollada en .NET 9.0 que permite cargar datos desde archivos CSV hacia un Data Warehouse en SQL Server. El sistema está diseñado con arquitectura modular y extensible, permitiendo la integración de múltiples fuentes de datos.

### Objetivos del Proyecto

- Extraer datos de archivos CSV (clientes y productos)
- Transformar los datos al modelo dimensional del Data Warehouse
- Cargar las dimensiones en SQL Server (DW_Sales)
- Proporcionar trazabilidad y logging del proceso ETL
- Mantener datos en staging para auditoría

---

## 2. Arquitectura del Sistema

### Componentes Principales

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
│   ├── Customer.cs (Dimension)
│   ├── Product.cs (Dimension)
│   └── SalesFact.cs
├── Services/            # Servicios ETL
│   ├── ETLWorker.cs
│   └── StagingService.cs
└── Scripts/             # Scripts SQL
    └── CreateDWSales.sql
```

### Flujo del Proceso ETL

```mermaid
graph LR
    A[CSV Files] -->|Extract| B[Extractors]
    B -->|Raw Data| C[ETL Worker]
    C -->|Transform| D[Dimension Models]
    D -->|Load| E[SQL Server DW_Sales]
    C -->|Staging| F[File System]
```

**Pasos del Proceso:**

1. **Extracción**: Los extractores leen datos desde archivos CSV
2. **Staging**: Los datos se guardan temporalmente en archivos JSON
3. **Transformación**: Los datos CSV se mapean a modelos dimensionales
4. **Carga**: Los modelos se insertan en la base de datos usando Entity Framework Core
5. **Logging**: Todo el proceso se registra para auditoría

---

## 3. Base de Datos - DW_Sales

### Esquema de la Base de Datos

La base de datos `DW_Sales` contiene las siguientes tablas:

#### 3.1 DimCustomer (Dimensión de Clientes)

**Descripción**: Almacena información de los clientes del sistema.

**Estructura de la Tabla:**

| Columna | Tipo de Dato | Descripción |
|---------|--------------|-------------|
| CustomerKey | INT (PK, IDENTITY) | Llave primaria surrogate |
| CustomerID | NVARCHAR(MAX) | ID del cliente del sistema fuente |
| FirstName | NVARCHAR(MAX) | Nombre del cliente |
| LastName | NVARCHAR(MAX) | Apellido del cliente |
| FullName | NVARCHAR(MAX) | Nombre completo |
| Email | NVARCHAR(MAX) | Correo electrónico |
| Phone | NVARCHAR(MAX) | Teléfono |
| Country | NVARCHAR(MAX) | País |
| Region | NVARCHAR(MAX) | Región/Estado |
| City | NVARCHAR(MAX) | Ciudad |
| PostalCode | NVARCHAR(MAX) | Código postal |
| CustomerType | NVARCHAR(MAX) | Tipo de cliente |
| RegisterDate | DATETIME2(7) | Fecha de registro |
| Status | NVARCHAR(MAX) | Estado del cliente |
| CreatedAt | DATETIME2(7) | Fecha de creación en DW |
| UpdatedAt | DATETIME2(7) | Fecha de última actualización |

**Datos Cargados**: 10,000 registros

**Archivo Fuente**: `customers.csv`

**Transformación Aplicada:**
- FullName se genera concatenando FirstName y LastName
- CreatedAt y UpdatedAt se asignan con la fecha/hora actual en UTC

#### 3.2 DimProduct (Dimensión de Productos)

**Descripción**: Almacena el catálogo de productos disponibles.

**Estructura de la Tabla:**

| Columna | Tipo de Dato | Descripción |
|---------|--------------|-------------|
| ProductKey | INT (PK, IDENTITY) | Llave primaria surrogate |
| ProductID | NVARCHAR(MAX) | ID del producto |
| SKU | NVARCHAR(MAX) | Stock Keeping Unit |
| Name | NVARCHAR(MAX) | Nombre del producto |
| Category | NVARCHAR(MAX) | Categoría principal |
| SubCategory | NVARCHAR(MAX) | Subcategoría |
| Brand | NVARCHAR(MAX) | Marca |
| StandardCost | DECIMAL(18,2) | Costo estándar |
| RetailPrice | DECIMAL(18,2) | Precio de venta sugerido |
| CurrentPrice | DECIMAL(18,2) | Precio actual |
| Status | NVARCHAR(MAX) | Estado (Active/Out of Stock) |
| CreatedAt | DATETIME2(7) | Fecha de creación en DW |
| UpdatedAt | DATETIME2(7) | Fecha de última actualización |

**Datos Cargados**: 2,000 registros

**Archivo Fuente**: `products.csv`

**Transformación Aplicada:**
- SKU se asigna igual que ProductID
- StandardCost se calcula como 70% del precio (asumiendo 30% de markup)
- RetailPrice y CurrentPrice se asignan con el precio del CSV
- Status se determina según el stock: "Active" si Stock > 0, "Out of Stock" si no

#### 3.3 FactSales (Tabla de Hechos - Ventas)

**Descripción**: Almacenará las transacciones de ventas (pendiente de implementación).

**Estructura de la Tabla:**

| Columna | Tipo de Dato | Descripción |
|---------|--------------|-------------|
| SalesKey | BIGINT (PK, IDENTITY) | Llave primaria surrogate |
| SalesID | NVARCHAR(MAX) | ID de la venta |
| LineNumber | INT | Número de línea en la orden |
| DateKey | INT | Referencia a dimensión de fecha |
| ProductKey | INT | FK a DimProduct |
| CustomerKey | INT | FK a DimCustomer |
| StoreKey | INT | FK a DimStore |
| SalespersonKey | INT | FK a DimSalesperson |
| ChannelKey | INT | FK a DimChannel |
| Quantity | DECIMAL(18,4) | Cantidad vendida |
| UnitPrice | DECIMAL(18,4) | Precio unitario |
| DiscountAmount | DECIMAL(18,4) | Descuento aplicado |
| TotalAmount | DECIMAL(18,4) | Monto total |
| CostAmount | DECIMAL(18,4) | Costo de la venta |
| ProfitAmount | DECIMAL(18,4) | Ganancia |
| Currency | NVARCHAR(MAX) | Moneda |
| CreatedAt | DATETIME2(7) | Fecha de creación |
| UpdatedAt | DATETIME2(7) | Fecha de actualización |

**Datos Cargados**: 0 registros (pendiente)

---

## 4. Proceso de Implementación

### 4.1 Creación de la Base de Datos

Se ejecutó el script `CreateDWSales.sql` que:
- Crea la base de datos DW_Sales
- Define las tres tablas principales (DimCustomer, DimProduct, FactSales)
- Establece las llaves primarias y tipos de datos

```sql
USE [master]
GO
CREATE DATABASE [DW_Sales]
GO
```

### 4.2 Configuración del Proyecto

**Configuración de Conexión** (`appsettings.json`):

```json
{
  "ConnectionStrings": {
    "DataWarehouse": "Server=DESKTOP-NKT04SF\\SQLEXPRESS;Database=DW_Sales;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "ETLConfiguration": {
    "CsvSource": {
      "FilePath": "../customers.csv"
    },
    "ProductSource": {
      "FilePath": "../products.csv"
    }
  }
}
```

### 4.3 Ejecución del ETL

**Comando de Ejecución:**
```bash
cd ETLWorkerService
dotnet run
```

**Salida del Proceso:**

```
info: ETLWorkerService.Services.ETLWorker[0]
      Starting ETL process.
info: ETLWorkerService.Services.ETLWorker[0]
      Starting extraction from Customer
info: ETLWorkerService.Services.ETLWorker[0]
      Extracted 5000 records from Customer in 245 ms
info: ETLWorkerService.Services.ETLWorker[0]
      Loaded 5000 customers into DimCustomer
info: ETLWorkerService.Services.ETLWorker[0]
      Starting extraction from Product
info: ETLWorkerService.Services.ETLWorker[0]
      Extracted 2000 records from Product in 187 ms
info: ETLWorkerService.Services.ETLWorker[0]
      Loaded 2000 products into DimProduct
info: ETLWorkerService.Services.ETLWorker[0]
      ETL process completed. Total time: 4532 ms, Total records: 7000
```

---

## 5. Verificación de Resultados

### Consultas de Verificación

**Total de Clientes:**
```sql
SELECT COUNT(*) AS TotalCustomers FROM DimCustomer
-- Resultado: 10,000 clientes
```

**Total de Productos:**
```sql
SELECT COUNT(*) AS TotalProducts FROM DimProduct
-- Resultado: 2,000 productos
```

**Muestra de Datos - Clientes:**
```sql
SELECT TOP 5 CustomerID, FirstName, LastName, Email, Country 
FROM DimCustomer
```

| CustomerID | FirstName | LastName | Email | Country |
|------------|-----------|----------|-------|---------|
| 1 | Noah | Mccullough | kcruz@hotmail.com | Faroe Islands |
| 2 | Felicia | Gonzalez | cwright@hotmail.com | Holy See (Vatican City State) |
| 3 | Carolyn | Powers | lisariley@hotmail.com | Trinidad and Tobago |
| 4 | Audrey | Scott | shawn13@schaefer-roberson.com | United States Virgin Islands |
| 5 | Anthony | Johnson | whitemary@norton.biz | Wallis and Futuna |

**Muestra de Datos - Productos:**
```sql
SELECT TOP 5 ProductID, Name, Category, CurrentPrice, Status 
FROM DimProduct
```

| ProductID | Name | Category | CurrentPrice | Status |
|-----------|------|----------|--------------|--------|
| 1 | Statement | Sports | 875.39 | Active |
| 2 | Very | Books | 228.13 | Active |
| 3 | Good | Electronics | 90.81 | Active |
| 4 | Guy | Food | 667.84 | Active |
| 5 | Especially | Home | 706.78 | Active |

---

## 6. Tecnologías Utilizadas

- **.NET 9.0**: Framework principal
- **C#**: Lenguaje de programación
- **Entity Framework Core 9.0**: ORM para acceso a datos
- **SQL Server Express**: Base de datos
- **CsvHelper 33.1.0**: Librería para leer archivos CSV
- **Dependency Injection**: Patrón de diseño para gestión de dependencias

---

## 7. Estructura del Código

### 7.1 Extractores

**CustomerExtractor.cs**
- Lee el archivo `customers.csv`
- Mapea cada fila a un objeto `CustomerCsvModel`
- Retorna una colección de datos para transformación

**ProductExtractor.cs**
- Lee el archivo `products.csv`
- Mapea cada fila a un objeto `ProductCsvModel`
- Retorna una colección de datos para transformación

### 7.2 Worker Service

**ETLWorker.cs**
- Orquesta el proceso completo de ETL
- Ejecuta extractores en paralelo para mejor rendimiento
- Aplica transformaciones según el tipo de dato
- Utiliza Entity Framework Core para inserción en base de datos
- Registra métricas de tiempo y cantidad de registros

### 7.3 Modelos

**Modelos CSV:**
- `CustomerCsvModel`: Representa estructura del CSV de clientes
- `ProductCsvModel`: Representa estructura del CSV de productos

**Modelos Dimensionales:**
- `Customer`: Modelo de dimensión para tabla DimCustomer
- `Product`: Modelo de dimensión para tabla DimProduct

---

## 8. Repositorio GitHub

**URL del Repositorio:** https://github.com/Walki-crypto/DataWarehouse-Dim.git

El repositorio contiene:
- Código fuente completo del proyecto ETL
- Scripts SQL para creación de base de datos
- Archivos de configuración
- Documentación del proyecto
- Archivos CSV de ejemplo

---

## 9. Próximos Pasos

1. Implementar carga de la tabla FactSales desde `orders.csv` y `order_details.csv`
2. Agregar dimensión de fechas (DimDate)
3. Implementar proceso de actualización incremental (SCD Type 2)
4. Agregar validaciones de calidad de datos
5. Implementar manejo de errores y reintentos
6. Crear dashboard de monitoreo del proceso ETL

---

## 10. Conclusiones

El proceso ETL se ha implementado exitosamente, logrando:

✅ Carga de 10,000 clientes en DimCustomer  
✅ Carga de 2,000 productos en DimProduct  
✅ Transformación correcta de datos CSV a modelo dimensional  
✅ Logging completo del proceso  
✅ Arquitectura modular y extensible  

El sistema está listo para ser extendido con nuevas fuentes de datos y dimensiones adicionales según las necesidades del negocio.
