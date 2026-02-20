import pandas as pd
import numpy as np
import warnings
from pathlib import Path
import matplotlib.pyplot as plt
warnings.filterwarnings('ignore')

#Lee los datos del fichero 'house.csv' en un dataframe.   
data = pd.read_csv('C:/Users/javier.puente.ext/Documents/PYTHON/Pandas/Material/Seccion-2-Estructuras_de_datos/Leccion 8 - Ejercicios/house.csv')

#Ejercicio 1
    #Añade una nueva columna al DF con nombre 'price_grp'. Esta columna tendrá valores entre 0 y 5, siendo 0 el 20% de fila con el precio más barato, y 5, el 20% de casas con el precio más caro.
price_grp = pd.qcut(data['price'], q = 5, labels = np.arange(5))
data = data.assign(price_grp = price_grp)
print(data.head(2))
    #Comprueba si hay valores missings, y si es así, sustituyelo por otro valor.
data.isna().sum()
    #¿Cuál es el precio medio de las casas?
data['price'].mean()

#Ejercicio 2
    #Genera un dataframe que contenga el número medio de baños ('bathrooms') y plantas ('floors') por cada valor de la variable 'condition'.
df1 = data.groupby('condition').agg({
    'bathrooms' : 'mean',
    'floors' : 'mean'
})
    #Genera otro dataframe con el precio min y máximo (mayores que 0) por cada valor de la variable 'condition'.
df2 = data.query('price>0').groupby('condition').agg({
    'price' : ['min', 'max']
})
print(df2)
    #Une ambos dataframes para tener un último DF con toda la info
#df = df1.join(df2, on = 'condition')
#print(df3)

#Ejercicio 3
    #Genera una pivot table que muestre el precio medio por planta y condición (floors y condition). Es decir, la tabla debe mostrar información del tipo:
pv = pd.pivot_table(data = data, index = 'condition', columns = 'floors', values = 'price', aggfunc=np.mean)
    #Rellena los valores missings con 0.
pv.fillna(0, inplace = True)
    #Por último, representa los valores de las casas de una planta en un gráfico de barras
pv[1.0].plot(kind = 'bar', figsize = (20, 8))