CREATE PROCEDURE TotalRecaudadoPorCategoria
AS
BEGIN
	SELECT 
		SUM(tp.importe) as "telepase_importe", 
		c.descripcion as "categoria_descripcion"
	FROM Telepase tp
	JOIN Vehiculos v on tp.patente = v.patente
	JOIN Tipos_Vehiculos tv on v.id_tipo_vehiculo = tv.id
	JOIN Categorias c on tv.id_categoria = c.id
	GROUP BY c.descripcion
END