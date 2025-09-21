CREATE PROCEDURE EditarVehiculos
@patente NVARCHAR(10),
@marca NVARCHAR(50),
@modelo NVARCHAR(50),
@id_tipo_vehiculo INT
AS
BEGIN
	UPDATE Vehiculos 
	SET
	marca = @marca,
	modelo = @modelo,
	id_tipo_vehiculo = @id_tipo_vehiculo
	WHERE patente = @patente
END