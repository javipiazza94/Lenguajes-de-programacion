-- Ejercicio de subconsultas
-- Identificar los 3 generos mas populares por cantidad de series, la series y su rating
-- Obtener los 3 géneros más populares con una subconsulta y un JOIN
SELECT 
    s.titulo AS 'Serie',
    s.genero AS 'Género',
    ROUND(AVG(e.rating_imdb), 2) AS 'Rating Promedio'
FROM series s
JOIN episodios e ON s.serie_id = e.serie_id
JOIN (
    SELECT genero
    FROM series
    GROUP BY genero
    ORDER BY COUNT(*) DESC
    LIMIT 3
) AS top_generos ON s.genero = top_generos.genero
GROUP BY s.serie_id, s.titulo, s.genero
ORDER BY s.genero, AVG(e.rating_imdb) DESC;


