USE master;
Go
EXEC sp_attach_db @dbname=N'Northwind',
@filename1=N'C:\folder1\Northwind.mdf'
GO