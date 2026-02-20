import pandas as pd
import numpy as np
import warnings
from pathlib import Path
import matplotlib.pyplot as plt
warnings.filterwarnings('ignore')

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')

df = data.drop_duplicates(subset = ['date'], keep='first')
df.shape

df.index = df['date']
df = df.drop(labels = ['date'], axis = 1)
df.head()

# Gráfico de líneas
df[['price']].plot(figsize = (20, 8))

# Gráfico de barras
df[['bathrooms']].plot(kind = 'bar', figsize = (20, 8))
df[['bathrooms', 'floors']].plot(kind = 'bar', figsize = (20, 8))

#Gráfico de puntos
df.plot(kind = 'scatter', x = 'yr_built', y = 'sqft_above', figsize = (10, 8))

#Gráfico de cajas - Boxplot
    #Los gráficos también pueden aplicarse a series de datos. Los boxplot nos pueden servir para detectar outliers o valores anómalos.
df[['bathrooms', 'floors']].plot(kind = 'box', figsize = (10, 8))
df['price'].plot(kind = 'box', figsize = (10, 8))

#Gráfico de tarta
df['condition'].value_counts(normalize = True).plot(kind = 'pie', figsize = (10, 8), legend = True)

