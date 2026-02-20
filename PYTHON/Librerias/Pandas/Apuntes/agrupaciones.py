import pandas as pd
import numpy as np
from pathlib import Path

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')

#"Group by" es un proceso que involucra uno o más de los siguientes pasos:
    #Dividir los datos en grupos según algunos criterios.
    #Aplicar una función a cada grupo de forma independiente.
    #Combinar los resultados en una estructura de datos.
    #Este proceso de agrupación y agregación es muy similar al que efectuamos en SQL.
    
g = data.groupby('condition')
g['price']
g['price'].mean()

#También, puedo realizar las agrupaciones por más de una columna, de manera que genero un multiIndex.
g = data.groupby(['condition','waterfront'])['price'].mean()

#Puedo convertir esa serie en un DF con el método to_frame() o reset_index()
g.reset_index()
dfg = g.to_frame()

#En lugar de agrupar por una columna, también es posible agrupar por un valor del indice.
dfg.groupby(level=1)['price'].mean()
dfg.groupby(level=1).mean()

#Hasta ahora, solo hemos usado una variable para la agregación, pero podemos aplicar la operación a más de una.
_ = data[['price','bathrooms','condition','waterfront']]
_.groupby(['condition','waterfront']).mean()

#Agregaciones.
    #Al realizar una agrupacion de distintas variables, podemos querer aplicar operaciones distintas a cada una de ellas. Para ello, usamos la agregación
data.groupby('condition').agg({
    'price' : 'mean',
    'bathrooms' : 'median',
    'waterfront' : 'max',
    'floors' : 'min'
})

#También puedo aplicar distintas operaciones a la misma columna agregada
agrupacion = data.groupby('condition').agg({
    'price' : [np.mean, np.min, np.max],
    'bathrooms' : 'median',
    'waterfront' : np.max,
    'floors' : ['min', 'max']
})
agrupacion['price']['amax']
agrupacion.stack(level=0)

#También podemos usar el método apply para personalizar la funcion que deseemos.
def media_mayores_1millon(x):
    return np.mean(x[x > 1_000_000])
data[['price','condition']].groupby('condition')['price'].apply(media_mayores_1millon)
