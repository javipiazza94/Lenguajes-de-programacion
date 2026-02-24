-- Identifica las series mas exitosas de Netflix usando CTE
-- Metodo: cantidad de episodios y rating promedio de IMDB
-- Tabla con 3 columnas: titulo, cantidad de episodios y rating promedio de IMDB
with datos_episodio as (
select serie_id, AVG(rating_imdb) as media_rating_IMDB, count(episodio_id) as cantidad_episodios  from episodios  GROUP BY serie_id
),

Lista_titulos_serie as (
select serie_id, titulo from series
)
select 
	Lista_titulos_serie.titulo  as 'Título de la Serie',
	datos_episodio.media_rating_IMDB as 'Media de los ratings IMBBD',
    datos_episodio.cantidad_episodios as 'Cantidad de episodios por serie'
from datos_episodio
inner join Lista_titulos_serie
on Lista_titulos_serie.serie_id = datos_episodio.serie_id
order by datos_episodio.media_rating_IMDB asc;
