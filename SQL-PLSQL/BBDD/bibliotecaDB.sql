CREATE DATABASE IF NOT EXISTS BibliotecaDB;
USE BibliotecaDB;

-- Creación de la tabla Libros
CREATE TABLE IF NOT EXISTS Libros (
    libro_id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(255) NOT NULL,
    autor VARCHAR(255),
    año_publicacion INT
);

-- Creación de la tabla Autores
CREATE TABLE IF NOT EXISTS Autores (
    autor_id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    apellido VARCHAR(255) NOT NULL,
    nacionalidad VARCHAR(255) NOT NULL,
    libro_id INT,
    FOREIGN KEY (libro_id) REFERENCES Libros(libro_id)
);

-- Creación de la tabla Lectores
CREATE TABLE IF NOT EXISTS Lectores (
    lector_id INT AUTO_INCREMENT PRIMARY KEY,
    apellido VARCHAR(255) NOT NULL,
    nacionalidad VARCHAR(255) NOT NULL
);

-- Creación de la tabla Prestamos
CREATE TABLE IF NOT EXISTS Prestamos (
    prestamo_id INT AUTO_INCREMENT PRIMARY KEY,
    lector_id INT,
    libro_id INT,
    horas_asignadas INT NOT NULL,
    FOREIGN KEY (lector_id) REFERENCES Lectores(lector_id) ON DELETE CASCADE,
    FOREIGN KEY (libro_id) REFERENCES Libros(libro_id) ON DELETE CASCADE
);