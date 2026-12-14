/*
  Preparación de una base vacía para STOXX.
  Ejecutar con una cuenta autorizada para CREATE DATABASE.
  Entity Framework Core crea las tablas al iniciar la aplicación por primera vez.
*/
IF DB_ID(N'Stoxx') IS NULL
BEGIN
    CREATE DATABASE [Stoxx];
END;
GO

SELECT name, state_desc
FROM sys.databases
WHERE name = N'Stoxx';
GO
