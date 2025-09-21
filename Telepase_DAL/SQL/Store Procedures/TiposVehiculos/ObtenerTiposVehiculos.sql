CREATE PROCEDURE ObtenerTiposVehiculos
AS
BEGIN
	SELECT 
		tv.id as "tipo_vehiculo_id", 
		tv.descripcion as "tipo_vehiculo_descripcion", 
		c.id as "categoria_id",
		c.descripcion as "categoria_descripcion",
		c.valor as "categoria_valor"
	FROM Tipos_Vehiculos tv 
	JOIN Categorias c ON tv.id_categoria = c.id
END