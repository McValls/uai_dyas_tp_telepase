CREATE PROCEDURE ObtenerTelepases
AS
BEGIN
	SELECT 
		tp.id as "telepase_id",
		tp.fecha as "telepase_fecha",
		tp.hora as "telepase_hora",
		tp.importe as "telepase_importe",
		v.patente, 
		v.marca, 
		v.modelo, 
		tv.id as "tipo_vehiculo_id", 
		tv.descripcion as "tipo_vehiculo_descripcion", 
		c.id as "categoria_id",
		c.descripcion as "categoria_descripcion",
		c.valor as "categoria_valor"
	FROM Telepase tp
	JOIN Vehiculos v ON tp.patente = v.patente
	JOIN Tipos_Vehiculos tv ON v.id_tipo_vehiculo = tv.id
	JOIN Categorias c ON tv.id_categoria = c.id
END