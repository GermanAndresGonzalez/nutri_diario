/* ==========================================================================
   NutriDiario - Ajuste sobre una base ya creada
   Archivo  : 03_Ajuste_EvaluacionRegla.sql
   Proposito: permitir NULL en EvaluacionRegla.ValorEsperado y ValorObtenido
              sin borrar datos. 01_Esquema.sql ya incluye este cambio, asi que
              en una base nueva este script no hace falta (es re-ejecutable).
   ========================================================================== */

USE [NutriDiario];
GO

ALTER TABLE dbo.EvaluacionRegla ALTER COLUMN ValorEsperado NVARCHAR (100) NULL;
GO

ALTER TABLE dbo.EvaluacionRegla ALTER COLUMN ValorObtenido NVARCHAR (100) NULL;
GO

PRINT 'EvaluacionRegla ajustada: ValorEsperado y ValorObtenido admiten NULL.';
GO
