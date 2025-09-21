CREATE PROCEDURE InsertarVehiculos
@patente NVARCHAR(10),
@marca NVARCHAR(50),
@modelo NVARCHAR(50),
@id_tipo_vehiculo INT
AS
BEGIN
	INSERT INTO Vehiculos (patente, marca, modelo, id_tipo_vehiculo)
	VALUES
	(@patente, @marca, @modelo, @id_tipo_vehiculo)
END