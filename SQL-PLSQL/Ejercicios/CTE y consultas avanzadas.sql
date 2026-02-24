-- CTE
WITH Lista_Episodios as (
select serie_id, episodio_id, titulo from episodios
),

Lista_Series as (
select serie_id, descripcion from series
)

select * from Lista_Episodios
left join Lista_Series
on Lista_Episodios.serie_id = Lista_Series.serie_id;

-- Funciones de ventana
-- Row_number() ordena filas con un calculo
with orden_series as(
select
	titulo,
    año_lanzamiento,
    row_number() over (order by año_lanzamiento asc) as orden_lanzamiento
from series
)
select * from orden_series limit 3;
-- Partition by() Parte por grupos
select 
	titulo,
    genero,
	año_lanzamiento,
    row_number() over (partition by genero order by año_lanzamiento asc) as ranking_genero
from series;
-- Rank() aplica mismo nº a los empates. Deja espacios y se salta valores en el ranking
select 
	titulo,
    rating_imdb,
    rank() OVER (ORDER BY rating_imdb DESC) as 'Ranking IMDb'
from episodios;
-- Dense_Rank() no deja espacios en los valores de clasificacion. Es siempre continua
select 
	titulo,
    rating_imdb,
    dense_rank() OVER (ORDER BY rating_imdb DESC) as 'Ranking IMDb'
from episodios;
-- RegExp Buscar por expresiones regulares
select 
	titulo,
    descripcion
from series
where descripcion regexp '(?i)el';

-- Ejercicio 1
with fecha_episodio as (
select serie_id, MIN(fecha_estreno) as primer_episodio from episodios  GROUP BY serie_id
),

Lista_titulos_serie as (
select serie_id, titulo from series
)
select 
	Lista_titulos_serie.titulo  as 'Título de la Serie',
	fecha_episodio.primer_episodio as 'Fecha del Primer Episodio'
from fecha_episodio
inner join Lista_titulos_serie
on Lista_titulos_serie.serie_id = fecha_episodio.serie_id
order by fecha_episodio.primer_episodio asc;

-- Ejercicio 2
with genero_series as (
select año_lanzamiento, count(*) as total_series from series where genero = 'Ciencia ficción' group by año_lanzamiento
)
select * from genero_series;

-- Ejercicio 3 
select 
	titulo,
    año_lanzamiento,
    row_number() over (order by año_lanzamiento desc) as clasificacion_global
from series;

-- Ejercicio 4
select 
	titulo,
    temporada,
    fecha_estreno,
    row_number() over (partition by  temporada order by fecha_estreno desc) as ranking_temporada
from episodios;

-- Ejercicio 5
select 
	titulo,
    temporada,
    rating_imdb,
    row_number() OVER (PARTITION BY temporada ORDER BY rating_imdb DESC) as 'Ranking IMDb'
from episodios
where serie_id = 2
order by temporada;

-- Ejercicio 6
select 
	titulo,
    rating_imdb,
    rank() OVER (ORDER BY rating_imdb DESC) as  ranking_imdb
from episodios;

-- Ejercicio 7
select 
	titulo,
    duracion,
    dense_rank() OVER (ORDER BY  duracion DESC) as  ranking_por_duracion
from episodios;
	