USE [master]
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DW_Sales')
BEGIN
    CREATE DATABASE [DW_Sales]
END
GO

USE [DW_Sales]
GO

-- Create DimProduct
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DimProduct]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DimProduct](
        [ProductKey] [int] IDENTITY(1,1) NOT NULL,
        [ProductID] [nvarchar](max) NULL,
        [SKU] [nvarchar](max) NULL,
        [Name] [nvarchar](max) NOT NULL,
        [Category] [nvarchar](max) NULL,
        [SubCategory] [nvarchar](max) NULL,
        [Brand] [nvarchar](max) NULL,
        [StandardCost] [decimal](18, 2) NULL,
        [RetailPrice] [decimal](18, 2) NULL,
        [CurrentPrice] [decimal](18, 2) NULL,
        [Status] [nvarchar](max) NULL,
        [CreatedAt] [datetime2](7) NULL,
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_DimProduct] PRIMARY KEY CLUSTERED ([ProductKey] ASC)
    )
END
GO

-- Create DimCustomer
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DimCustomer]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DimCustomer](
        [CustomerKey] [int] IDENTITY(1,1) NOT NULL,
        [CustomerID] [nvarchar](max) NULL,
        [FirstName] [nvarchar](max) NULL,
        [LastName] [nvarchar](max) NULL,
        [FullName] [nvarchar](max) NULL,
        [Email] [nvarchar](max) NULL,
        [Phone] [nvarchar](max) NULL,
        [Country] [nvarchar](max) NULL,
        [Region] [nvarchar](max) NULL,
        [City] [nvarchar](max) NULL,
        [PostalCode] [nvarchar](max) NULL,
        [CustomerType] [nvarchar](max) NULL,
        [RegisterDate] [datetime2](7) NULL,
        [Status] [nvarchar](max) NULL,
        [CreatedAt] [datetime2](7) NULL,
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_DimCustomer] PRIMARY KEY CLUSTERED ([CustomerKey] ASC)
    )
END
GO

-- Create FactSales
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FactSales]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[FactSales](
        [SalesKey] [bigint] IDENTITY(1,1) NOT NULL,
        [SalesID] [nvarchar](max) NULL,
        [LineNumber] [int] NOT NULL,
        [DateKey] [int] NOT NULL,
        [ProductKey] [int] NOT NULL,
        [CustomerKey] [int] NULL,
        [StoreKey] [int] NULL,
        [SalespersonKey] [int] NULL,
        [ChannelKey] [int] NULL,
        [Quantity] [decimal](18, 4) NOT NULL,
        [UnitPrice] [decimal](18, 4) NOT NULL,
        [DiscountAmount] [decimal](18, 4) NOT NULL,
        [TotalAmount] [decimal](18, 4) NOT NULL,
        [CostAmount] [decimal](18, 4) NOT NULL,
        [ProfitAmount] [decimal](18, 4) NOT NULL,
        [Currency] [nvarchar](max) NULL,
        [CreatedAt] [datetime2](7) NULL,
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_FactSales] PRIMARY KEY CLUSTERED ([SalesKey] ASC)
    )
END
GO
