USE Telepase;

INSERT INTO Categorias (id, descripcion, valor) VALUES
(1, 'Moto A1', 3500.00),
(2, 'Auto B2', 4500.00),
(3, 'Camioneta B2', 5200.00),
(4, 'Camión C1', 9800.00),
(5, 'Camion c/ acoplado C2', 16500.00);

INSERT INTO Tipos_Vehiculos (id, descripcion, id_categoria) VALUES
(1, 'Motocicleta', 1),
(2, 'Automóvil', 2),
(3, 'Camioneta', 3),
(4, 'Camión', 4),
(5, 'Camión con acoplado', 5);