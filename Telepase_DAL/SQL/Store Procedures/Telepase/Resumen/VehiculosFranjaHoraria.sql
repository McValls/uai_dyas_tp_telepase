CREATE PROCEDURE VehiculosFranjaHoraria
@fecha as date,
@hora_inicio as time,
@hora_fin as time
AS
BEGIN
	SELECT 
		COUNT(1) as "cantidad_vehiculos"
	FROM Telepase tp
	WHERE tp.fecha = @fecha
	AND tp.hora BETWEEN @hora_inicio AND @hora_fin
END