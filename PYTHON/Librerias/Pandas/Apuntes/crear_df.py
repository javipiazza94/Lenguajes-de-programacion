import pandas as pd
import numpy as np

#Creamos la serie con numpy
valores = np.array([[1, 2], [3, 4], [5, 6]])

#Se puede crear con forma de lista 
Lista = [[1, 2], [3, 4], [5, 6]]

#Con un diccionario
CCAA = ['Cataluña', 'Pais Vasco', 'Galicia', 'Andalucia']
Poblacion = [7500000, 2500000, 3000000, 9000000]
dict1 = {'Comunidades Autonomas': CCAA, 'Poblacion': Poblacion}

#Creamos el Dataframe
df = pd.DataFrame(valores, index=['row1', 'row2', 'row3'], columns=['col1', 'col2'])
print(df)
df2 = pd.DataFrame(Lista, index=['row1', 'row2', 'row3'], columns=['col1', 'col2'])
print(df2)
df3 = pd.DataFrame(dict1)
print(df3)

#