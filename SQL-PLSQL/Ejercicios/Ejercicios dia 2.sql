-- Actor que ha participado en la mayor cantidad de series
select a.nombre, s.actor_id, count(serie_id) as numero_series 
from actuaciones s 
join actores a 
ON s.actor_id = a.actor_id 
group by actor_id 
order by numero_series DESC LIMIT 1;

-- Serie con rating imbd promedio mas alto
SELECT AVG(rating_imdb) AS promedio_rating, serie_id 
FROM episodios 
GROUP BY serie_id 
ORDER BY promedio_rating 
DESC LIMIT 1;

SELECT s.titulo, AVG(e.rating_imdb) AS avg_rating 
FROM episodios e 
JOIN series s ON e.serie_id = s.serie_id 
GROUP BY s.titulo 
ORDER BY avg_rating DESC LIMIT 1;

-- Episodio mas largo
select titulo, max(duracion) as maxima_duracion 
from episodios 
group by titulo 
order by maxima_duracion desc limit 1;
