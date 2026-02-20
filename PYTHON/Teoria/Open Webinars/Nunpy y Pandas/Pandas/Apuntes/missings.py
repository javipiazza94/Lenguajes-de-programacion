import pandas as pd
import numpy as np
from pathlib import Path

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')
data.head(2)
data.isna().sum()

# Añadimos varios valores missings
_ = data.sample(frac = 0.05)
data['price'] = pd.Series([np.nan if i in _.index.values else v for i,v in zip(np.arange(len(data)), data['price'])])
_ = data.sample(frac = 0.05)
data['bedrooms'] = pd.Series([np.nan if i in _.index.values else v for i,v in zip(np.arange(len(data)), data['bedrooms'])])
data.isna().sum()
print(data['bedrooms'].value_counts(dropna = False))

# Con notna() podemos filtrar los valores missing
data[data['price'].notna()]['price']

#Otra opción es con la funcion query, y aprovechando que nan == nan = False
data.query('bedrooms == bedrooms').shape

#Calculos en columnas con datos missings
data['bedrooms'].mean(skipna = True)
data['bedrooms'].min(skipna = False)

#Fillna para rellenar los valores missings
_ = data['bedrooms'].fillna(value = -1)
pd.Series(_).value_counts()

#Tambien podemos rellenar con el valor anterior o posterior.
_ = data['bedrooms'].fillna(method='backfill')
pd.Series(_).value_counts()

#Es posible que queramos simplemente excluir aquellas columnas o filas que tengan algun NaN. Para hacer esto, use dropna ():
# axis = 'index' elimina todas las filas con algun nan
data.dropna(axis = 'index', how = 'any').shape

# axis = 'columns' elimina todas las columnas con algun nan
data.dropna(axis = 'columns', how = 'any').shape
