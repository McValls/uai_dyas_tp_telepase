CREATE PROCEDURE InsertarTelepase
@patente NVARCHAR(10),
@fecha date,
@hora time,
@importe decimal(10,2)
AS
BEGIN
	INSERT INTO Telepase (id, patente, fecha, hora, importe)
	VALUES
	((SELECT GREATEST(MAX(id) + 1, 1) FROM Telepase), @patente, @fecha, @hora, @importe)
END