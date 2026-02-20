import pandas as pd
import numpy as np
from pathlib import Path

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')
data.tail()
data.head()
data.shape
data.dtypes
data.describe(include='all')

# Media cada columna
data.mean(axis = 0)
data.median(axis = 0)
data.isna().sum() #numero de missings

#value_counts() - Ofrece un conteo de las veces que aparece cada valor
data['bedrooms'].value_counts()
data['bedrooms'].value_counts(normalize = True) #los devuelve en porcentaje

# cut y qcut. Permite crear agrupaciones de valores
pd.qcut(data['price'], q = 5) #segmento del mismo tamaño en numero de elementos (filas) del dataframe
pd.qcut(data['price'], q = 5).value_counts()
pd.cut(data['bedrooms'], bins = 2).value_counts() #son intervalos homogeneos, por lo tanto lo que devuelve es el numero de elementos de cada intervalo
pd.cut(data['bedrooms'], bins = [-1, 3, 8, 10], labels=['menos de 3', 'entre 3 y 8', 'mas de 10'])

# sort_values - Ordena el DF por el valor de una columna
data.sort_values(by = 'bedrooms', ascending = True, inplace=False).head()

#copy : Crear una copia. Si creamos la copia con deep = False, los cambios se verán reflejados en ella. En cambio, esto no ocurrirá con deep = True.
_ = data.query('bedrooms == 0')
d = _.copy(deep = False)
_.iat[0,2] = 10.0