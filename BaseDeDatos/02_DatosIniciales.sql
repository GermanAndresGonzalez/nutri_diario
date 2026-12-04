/* ==========================================================================
   NutriDiario - Datos iniciales
   Archivo  : 02_DatosIniciales.sql
   Motor    : SQL Server 2016 o superior
   Proposito: cargar el catalogo de alimentos precargados (UsuarioId NULL).
   Requiere : haber ejecutado 01_Esquema.sql.
   Notas    : - El script es re-ejecutable: inserta solo los alimentos que
                todavia no existen con el mismo Nombre y UsuarioId NULL.
              - Codigos de Grupo (enumeracion GrupoAlimentario):
                    1 = VerduraVerde   2 = Proteina   3 = Almidon
                    4 = Grasa          5 = Fruta       6 = Lacteo
                    7 = Dulce          8 = Otro
                    9 = Bebida        10 = BebidaAlcoholica
              - Codigos de Clasificacion (enumeracion ClasificacionAlimento):
                    0 = SinClasificar  1 = Recomendado
                    2 = Neutro         3 = NoDeseable
   ========================================================================== */

SET NOCOUNT ON;
GO

USE [NutriDiario];
GO

IF OBJECT_ID(N'dbo.Alimento', N'U') IS NULL
BEGIN
    RAISERROR (N'No existe dbo.Alimento: ejecutar primero 01_Esquema.sql.', 16, 1);
    SET NOEXEC ON;
END
GO

/* Grupo 1 = VerduraVerde / Clasificacion 1 = Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Lechuga', 1, 1),
        (N'Acelga', 1, 1),
        (N'Espinaca', 1, 1),
        (N'Brocoli', 1, 1),
        (N'Zapallito', 1, 1),
        (N'Pepino', 1, 1),
        (N'Tomate', 1, 1),
        (N'Morron', 1, 1),
        (N'Cebolla', 1, 1),
        (N'Zanahoria', 1, 1),
        (N'Berenjena', 1, 1),
        (N'Repollo', 1, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 2 = Proteina / Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Pechuga de pollo', 2, 1),
        (N'Carne vacuna magra', 2, 1),
        (N'Huevo', 2, 1),
        (N'Merluza', 2, 1),
        (N'Lentejas', 2, 1),
        (N'Garbanzos', 2, 1),
        (N'Porotos', 2, 1),
        (N'Atun al agua', 2, 1),
        (N'Salmon', 2, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 2 = Proteina / Neutro y NoDeseable */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Jamon cocido', 2, 2),
        (N'Carne de cerdo', 2, 2),
        (N'Salchicha', 2, 3)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 3 = Almidon / Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Arroz blanco', 3, 1),
        (N'Fideos', 3, 1),
        (N'Papa', 3, 1),
        (N'Avena', 3, 1),
        (N'Batata', 3, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 3 = Almidon / Neutro */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Pan blanco', 3, 2),
        (N'Pan integral', 3, 2),
        (N'Mandioca', 3, 2),
        (N'Polenta', 3, 2),
        (N'Galletitas de agua', 3, 2)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 4 = Grasa / Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Aceite de oliva', 4, 1),
        (N'Palta', 4, 1),
        (N'Nueces', 4, 1),
        (N'Almendras', 4, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 4 = Grasa / Neutro */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Aceite de girasol', 4, 2),
        (N'Manteca', 4, 2)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 5 = Fruta / Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Manzana', 5, 1),
        (N'Banana', 5, 1),
        (N'Naranja', 5, 1),
        (N'Pera', 5, 1),
        (N'Frutilla', 5, 1),
        (N'Uva', 5, 1),
        (N'Sandia', 5, 1),
        (N'Durazno', 5, 1),
        (N'Kiwi', 5, 1),
        (N'Mandarina', 5, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 6 = Lacteo / Recomendado */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Leche descremada', 6, 1),
        (N'Yogur natural', 6, 1),
        (N'Queso fresco', 6, 1),
        (N'Ricota', 6, 1)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 6 = Lacteo / Neutro */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Leche entera', 6, 2),
        (N'Queso cremoso', 6, 2)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 7 = Dulce / NoDeseable */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Facturas', 7, 3),
        (N'Alfajor', 7, 3),
        (N'Chocolate', 7, 3),
        (N'Helado', 7, 3),
        (N'Dulce de leche', 7, 3),
        (N'Galletitas dulces', 7, 3)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 7 = Dulce / Neutro */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Mermelada', 7, 2)
     ) AS v (Nombre, Grupo, Clasificacion)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Alimento AS a
    WHERE a.Nombre = v.Nombre
      AND a.UsuarioId IS NULL
);
GO

/* Grupo 9 = Bebida (sin alcohol) y Grupo 10 = BebidaAlcoholica */
INSERT INTO dbo.Alimento (Nombre, Grupo, Clasificacion)
SELECT v.Nombre, v.Grupo, v.Clasificacion
FROM (VALUES
        (N'Agua mineral', 9, 1),
        (N'Soda', 9, 1),
        (N'Te', 9, 1),
        (N'Cafe', 9, 2),
        (N'Yerba mate', 9, 2),
        (N'Jugo de naranja exprimido', 9, 2),
        (N'Jugo en caja', 9, 3),
        (N'Agua saborizada', 9, 3),
        (N'Gaseosa', 9, 3),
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

/* Resumen de la carga */
DECLARE @TotalPrecargados INT;

SELECT @TotalPrecargados = COUNT(*)
FROM dbo.Alimento
WHERE UsuarioId IS NULL;

PRINT 'Alimentos precargados en el catalogo: ' + CONVERT(VARCHAR (10), @TotalPrecargados);
GO

/* Reactiva la ejecucion si el control anterior la habia desactivado */
SET NOEXEC OFF;
GO

/* ==========================================================================
   VERIFICACION (bloque comentado: descomentar para ejecutar)

   -- 1) Cantidad de alimentos precargados por grupo
   SELECT
       Grupo,
       CASE Grupo
           WHEN 1 THEN 'VerduraVerde'
           WHEN 2 THEN 'Proteina'
           WHEN 3 THEN 'Almidon'
           WHEN 4 THEN 'Grasa'
           WHEN 5 THEN 'Fruta'
           WHEN 6 THEN 'Lacteo'
           WHEN 7 THEN 'Dulce'
           WHEN 8 THEN 'Otro'
           ELSE 'Desconocido'
       END AS GrupoNombre,
       COUNT(*) AS Cantidad
   FROM dbo.Alimento
   WHERE UsuarioId IS NULL
   GROUP BY Grupo
   ORDER BY Grupo;

   -- 2) Total de alimentos precargados
   SELECT COUNT(*) AS TotalPrecargados
   FROM dbo.Alimento
   WHERE UsuarioId IS NULL;

   -- 3) Cantidad por clasificacion
   SELECT Clasificacion, COUNT(*) AS Cantidad
   FROM dbo.Alimento
   WHERE UsuarioId IS NULL
   GROUP BY Clasificacion
   ORDER BY Clasificacion;

   -- 4) Nombres duplicados (deberia devolver 0 filas)
   SELECT Nombre, COUNT(*) AS Cantidad
   FROM dbo.Alimento
   WHERE UsuarioId IS NULL
   GROUP BY Nombre
   HAVING COUNT(*) > 1;
   ========================================================================== */
