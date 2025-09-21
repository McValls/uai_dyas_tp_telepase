CREATE PROCEDURE EliminarVehiculos
@patente NVARCHAR(10)
AS
BEGIN
	DELETE FROM Vehiculos WHERE patente = @patente
END