import pandas as pd
import numpy as np
from pathlib import Path

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')
data.head(2)

#Es habitual tener que trabajar con varios dataframes. A veces, necesitamos unir o concatenar dichos dataframes. Lo hacemos de la siguiente forma:
df1 = data.iloc[0:10]
df1.head()
df2 = data.iloc[-10:]
df2.head()

#¿Cómo genero un único DF con los datos de ambos? Lo hago con el método concat
df = pd.concat([df1, df2], axis = 0)
print(df.shape)
df.head()
df = pd.concat([df1, df2], axis = 0, keys = ['head', 'tail'])
print(df.shape)
df.head()
df.loc['tail'].head()

#También podemos realizar la concatenación con el método append.
df1.append(df2, ignore_index=True).head()

#Qué ocurre si es el caso contrario? Es decir, si tengo el 2 dataframes con los mismos índices, pero distintas columnas. También puedo concatenarlos.
df1 = data.loc[0:10, ['price', 'bedrooms']]
df2 = data.loc[0:10, ['city', 'statezip', 'country']]
df = pd.concat([df1, df2], axis = 1)

#Join 2 DF, de manera similar a dos tablas de BBDD
df1 = data.loc[0:10, ['city', 'price', 'bedrooms']]
df2 = data.loc[0:10, ['city', 'statezip', 'country']]
df = df1.merge(df2, how = 'left', left_on = 'city', right_on = 'city')

#En este ejemplo, hemos cruzado por una sola columna, pero podemos hacerlo por varias: left_on = [columna1, columna2], right_on = [columna1, columna2]
#Join tiene un funcionamiento similar, pero lo solemos hacer por indice.
df = df1.join(df2, lsuffix = '_x', rsuffix = '_y')

