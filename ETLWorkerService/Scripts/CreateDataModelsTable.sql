-- Script para crear la tabla DataModels en la base de datos Citeru
-- Ejecuta este script en SQL Server Management Studio o Azure Data Studio

USE [Citeru]
GO

-- Verificar si la tabla existe y eliminarla si es necesario
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DataModels]') AND type in (N'U'))
BEGIN
    PRINT 'La tabla DataModels ya existe. Eliminándola...'
    DROP TABLE [dbo].[DataModels]
END
GO

-- Crear la tabla DataModels
CREATE TABLE [dbo].[DataModels] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(255) NOT NULL,
    [Value] NVARCHAR(MAX) NULL
)
GO

-- Crear índice en Name para mejorar búsquedas
CREATE INDEX IX_DataModels_Name ON [dbo].[DataModels]([Name])
GO

-- Insertar algunos datos de ejemplo (opcional)
INSERT INTO [dbo].[DataModels] ([Name], [Value])
VALUES 
    ('Ejemplo 1', 'Valor de ejemplo 1'),
    ('Ejemplo 2', 'Valor de ejemplo 2'),
    ('Ejemplo 3', 'Valor de ejemplo 3')
GO

PRINT 'Tabla DataModels creada exitosamente con datos de ejemplo.'
GO

