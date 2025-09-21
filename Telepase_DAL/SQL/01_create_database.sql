CREATE DATABASE Telepase;

USE Telepase;

CREATE TABLE Categorias (
	id INT NOT NULL PRIMARY KEY,
	descripcion NVARCHAR(50) NOT NULL,
	valor DECIMAL(10,2) NOT NULL
);

CREATE TABLE Tipos_Vehiculos (
	id INT NOT NULL PRIMARY KEY,
	descripcion NVARCHAR(50) NOT NULL,
	id_categoria INT NOT NULL,
	FOREIGN KEY (id_categoria) REFERENCES Categorias(id)
);

CREATE TABLE Vehiculos (
	patente NVARCHAR(10) NOT NULL PRIMARY KEY,
	marca NVARCHAR(50) NOT NULL,
	modelo NVARCHAR(50) NOT NULL,
	id_tipo_vehiculo INT NOT NULL,
	FOREIGN KEY (id_tipo_vehiculo) REFERENCES Tipos_Vehiculos(id)
);

CREATE TABLE Telepase (
	id INT NOT NULL PRIMARY KEY,
	fecha date NOT NULL,
	hora time NOT NULL,
	patente nvarchar(10) not null,
	importe decimal(10,2) not null,
	FOREIGN KEY (patente) REFERENCES Vehiculos(patente)
);