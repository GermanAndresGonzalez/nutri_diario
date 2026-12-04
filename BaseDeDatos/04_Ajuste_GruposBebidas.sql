/* ==========================================================================
   NutriDiario - Ajuste sobre una base ya creada
   Archivo  : 04_Ajuste_GruposBebidas.sql
   Proposito: agregar los grupos alimentarios 9 = Bebida y
              10 = BebidaAlcoholica sin borrar datos:
              - amplia los CHECK de Grupo en las 4 tablas que lo usan;
              - pasa al grupo Bebida los precargados Gaseosa, Agua mineral,
                Cafe y Yerba mate;
              - agrega bebidas precargadas nuevas.
   Notas    : re-ejecutable. En una base nueva no hace falta: 01_Esquema.sql
              y 02_DatosIniciales.sql ya incluyen estos cambios.
   ========================================================================== */

USE [NutriDiario];
GO

IF OBJECT_ID(N'dbo.CK_ReglaComposicion_Grupo', N'C') IS NOT NULL ALTER TABLE dbo.ReglaComposicion DROP CONSTRAINT CK_ReglaComposicion_Grupo;
ALTER TABLE dbo.ReglaComposicion ADD CONSTRAINT CK_ReglaComposicion_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10));
GO

IF OBJECT_ID(N'dbo.CK_Alimento_Grupo', N'C') IS NOT NULL ALTER TABLE dbo.Alimento DROP CONSTRAINT CK_Alimento_Grupo;
ALTER TABLE dbo.Alimento ADD CONSTRAINT CK_Alimento_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10));
GO

IF OBJECT_ID(N'dbo.CK_Restriccion_Grupo', N'C') IS NOT NULL ALTER TABLE dbo.Restriccion DROP CONSTRAINT CK_Restriccion_Grupo;
ALTER TABLE dbo.Restriccion ADD CONSTRAINT CK_Restriccion_Grupo CHECK (Grupo IS NULL OR Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10));
GO

IF OBJECT_ID(N'dbo.CK_ItemIngerido_Grupo', N'C') IS NOT NULL ALTER TABLE dbo.ItemIngerido DROP CONSTRAINT CK_ItemIngerido_Grupo;
ALTER TABLE dbo.ItemIngerido ADD CONSTRAINT CK_ItemIngerido_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10));
GO

/* Precargados que pasan a Bebida */
UPDATE dbo.Alimento
SET Grupo = 9
WHERE UsuarioId IS NULL
  AND Nombre IN (N'Gaseosa', N'Agua mineral', N'Cafe', N'Yerba mate');
GO

/* Bebidas nuevas precargadas */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Soda', 9, 1),
        (N'Te', 9, 1),
        (N'Jugo de naranja exprimido', 9, 2),
        (N'Jugo en caja', 9, 3),
        (N'Agua saborizada', 9, 3),
        (N'Bebida energizante', 9, 3),
        (N'Cerveza', 10, 3),
        (N'Vino tinto', 10, 3),
        (N'Vino blanco', 10, 3),
        (N'Sidra', 10, 3),
        (N'Fernet', 10, 3),
        (N'Whisky', 10, 3)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

PRINT 'Grupos Bebida y BebidaAlcoholica habilitados.';
GO
