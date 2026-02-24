-- Subconsultas
select serie_id from series where titulo = 'The Office';
select * from episodios where serie_id =13;
select * from episodios where serie_id = (select serie_id from series where titulo = 'The Office');
-- Condicionales
select titulo, rating_imdb, if(rating_imdb>=9, 'Alto', 'Bajo') as 'Categoria Rating' from episodios;
select nombre, fecha_nacimiento, 
	if(YEAR(fecha_nacimiento)>1996, 'Gen Z', 'Viejos') as 'Categoria Generacion' 
from actores;
SELECT 
    nombre, 
    fecha_nacimiento,
    CASE
        WHEN YEAR(fecha_nacimiento) >= 1997 THEN 'Gen Z'
        WHEN YEAR(fecha_nacimiento) BETWEEN 1981 AND 1996 THEN 'Millennial'
        WHEN YEAR(fecha_nacimiento) BETWEEN 1965 AND 1980 THEN 'Gen X'
        WHEN YEAR(fecha_nacimiento) BETWEEN 1946 AND 1964 THEN 'Baby Boomer'
        ELSE 'Silent Generation'
    END AS 'Categoria Generacion'
FROM actores;
SELECT 
    titulo, 
    año_lanzamiento,
    CASE
        WHEN año_lanzamiento >= 2020 THEN 'Nueva'
        WHEN año_lanzamiento BETWEEN 2010 AND 2019 THEN 'Reciente'
        WHEN año_lanzamiento BETWEEN 2000 AND 2009 THEN 'Milenial'
        ELSE 'Antigua'
    END AS 'Categoria serie'
FROM series;
describe series;
-- Metodos
select * from episodios where cast(fecha_estreno as date) > '2010-01-01';
select fecha_estreno, year(fecha_estreno) from episodios;
select fecha_estreno, month(fecha_estreno) from episodios;
select fecha_estreno, day(fecha_estreno) from episodios;
select fecha_estreno, date_add(fecha_estreno, interval 30 day) from episodios;
select fecha_estreno, date_add(fecha_estreno, interval 30 month) from episodios;
select fecha_estreno, date_add(fecha_estreno, interval -30 year) from episodios;
select *, datediff( curdate(), fecha_estreno) as dias_estreno from episodios;
SELECT CONCAT('Serie: ', titulo) AS 'Titulo Formateado'FROM Series;
SELECT UPPER(titulo) AS 'Titulo en MAYÚSCULAS' FROM Series;
SELECT LOWER(titulo) AS 'Titulo en minúsculas' FROM Series;
SELECT length(titulo) AS 'Titulo longitud' FROM Series;
SELECT SUBSTRING(titulo, 1, 5) AS 'Inicio del Titulo' FROM Series;
SELECT REPLACE(titulo, 'The', 'La') AS 'Titulo Traducido'FROM Series;
SELECT CONCAT(UPPER(titulo), ' (', año_lanzamiento, ')') AS 'Titulo Completo' FROM Series;
SELECT titulo FROM Series WHERE titulo LIKE 'S%';
SELECT 
	titulo,
    left(titulo, 3) as inicio,
    right(titulo, 3) as final
FROM series;
SELECT 
    titulo, 
    ROUND(duracion) AS 'Duración Redondeada'
FROM episodios;
SELECT 
    titulo, 
    CEIL(duracion) AS 'Duración Ceil',     -- Redondea hacia arriba
    FLOOR(duracion) AS 'Duración Floor'    -- Redondea hacia abajo
FROM episodios;
SELECT 
    titulo,
    duracion,
    FLOOR(duracion / 60) AS 'Horas',
    MOD(duracion, 60) AS 'Minutos'
FROM episodios;
SELECT 
    titulo,
    duracion,
    ABS(duracion) AS 'Duración Absoluta'
FROM episodios;
SELECT 
    titulo,
    duracion,
    POWER(duracion, 2) AS 'Duración al Cuadrado',
    SQRT(duracion) AS 'Raíz Cuadrada de Duración'
FROM episodios;
SELECT 
    titulo, 
    duracion
FROM episodios
WHERE duracion > (SELECT AVG(duracion) FROM episodios);
SELECT 
    titulo, 
    duracion, 
    ROUND(duracion / 60, 2) AS 'Duración en Horas'
FROM episodios;

	
-- Ejercicio 1
SELECT titulo 
FROM series
WHERE serie_id IN (
    SELECT serie_id 
    FROM episodios 
    GROUP BY serie_id 
    HAVING AVG(rating_imdb) > 8
);

-- Ejercicio 2
SELECT 
    titulo, 
    CASE
        WHEN año_lanzamiento >= 2010 THEN 'Reciente' 
        ELSE 'Antigua'
    END AS  'Antigüedad'
FROM series;

-- Ejercicio 3
SELECT 
    titulo, 
    CASE
        WHEN año_lanzamiento >= 2010 THEN 'Reciente' 
        ELSE 'Antigua'
    END AS  'Antigüedad'
FROM series;

-- Ejercicio 4
SELECT 
    titulo, 
    CASE
        WHEN genero = 'Drama' THEN 'Dramático'
		WHEN genero = 'Comedia' THEN 'Divertido'
        ELSE 'Otro'
    END AS 'Categoría de Género'
FROM series;

-- Ejercicio 5
SELECT 
    titulo, 
    CAST(año_lanzamiento AS CHAR) AS 'Año de Lanzamiento'
FROM Series;

-- Ejercicio 6
SELECT 
	UPPER(titulo) AS titulo_mayusculas 
FROM Series;

-- Ejercicio 7
SELECT 
	substr(titulo, 1, 5) AS primeros_cinco_caracteres
FROM episodios;

-- Ejercicio 8
SELECT 
	ceiling(rating_imdb) as rating_redondeado
FROM episodios;
