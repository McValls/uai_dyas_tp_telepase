CREATE PROCEDURE TotalRecaudado
AS
BEGIN
	SELECT 
		SUM(tp.importe) as "telepase_importe"
	FROM Telepase tp
END