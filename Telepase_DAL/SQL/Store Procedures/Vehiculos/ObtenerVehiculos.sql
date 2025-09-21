CREATE PROCEDURE ObtenerVehiculos
AS
BEGIN
	SELECT 
		v.patente, 
		v.marca, 
		v.modelo, 
		tv.id as "tipo_vehiculo_id", 
		tv.descripcion as "tipo_vehiculo_descripcion", 
		c.id as "categoria_id",
		c.descripcion as "categoria_descripcion",
		c.valor as "categoria_valor"
	FROM Vehiculos v
	JOIN Tipos_Vehiculos tv ON v.id_tipo_vehiculo = tv.id
	JOIN Categorias c ON tv.id_categoria = c.id
END