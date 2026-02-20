import pandas as pd
import numpy as np
from pathlib import Path

#Lee los datos del fichero 'house.csv' en un dataframe.   
df= pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion 3 - Operaciones con dataframes/data/pivot_data.csv')
print(df.head(10))

# Yo puedo consultar los valores de variable = "A" de una forma muy facil:
df[df['variable'] == "A"]

# Pero supongamos que deseamos realizar operaciones de series de tiempo con las variables. 
# Una mejor representación sería donde las columnas son las variables únicas y un índice de fechas identifica las observaciones individuales. Para ello, usamos la pivot 
_ = df.pivot(index='date', columns='variable', values='value')
_ = df.pivot(index='variable2', columns='variable', values='date')
_.shape
_.index

# Además, podemos realizar la agrupación por dos o más variables:
_ = df.pivot(index=['date', 'variable'], columns='variable2', values='value')
_.index

# Estrechamente relacionados con el método pivot () están los métodos stack() y unstack()disponibles tanto en Series como DataFrame.
# Stack(): Disminuye el nº de columnas. "Deshace" el pivot table.
# Unstack(): Mueve uno de los indices a nivel columna.
stack = _.stack().to_frame()

# Podemos ver como la "variable2", que antes en el DF anterior estaba formada por 3 columnas (una por cada valor), ahora solo cuenta como una, incrementando el nº de filas.
stack.unstack(level = 0)
stack.unstack(level = 1)

# También podemos aplicar el unstack a más de una variable
stack.unstack(level=['date','variable'])

#melt. La función melt nos sirve para convertir el nombre de varias variables en el dominio de una sola
data_cal = pd.DataFrame({'nombre': ['Antonio', 'Maria'],
                'apellido': ['Lopez', 'Jimenez'],
                'nota': [7, 8.9],
                'num_asignaturas': [3, 5]})

data_cal.melt(id_vars=['nombre','apellido'])

# pivot_table()
# pivot ¡() proporciona pivotamiento de propósito general con varios tipos de datos (cadenas, numéricos, etc.),
# pandas también proporciona pivot_table() para pivotar con agregación de datos numéricos. La función pivot_table() se puede utilizar para crear tablas dinámicas.
# Podemos usarla de la misma forma que pivot(), o...
pd.pivot_table(data = df, index = 'date', columns='variable', values = 'value')
pd.pivot_table(data = df, index = ['date', 'variable2'], columns='variable', values = 'value')

#Podemos realizar agraciones y cálculos...
pd.pivot_table(data = df, index = 'date', columns='variable2', values = 'value', aggfunc='mean')

