import pandas as pd
import numpy as np
import time

# Ejemplo de uso
peso_actual = 86  # Peso actual en kilogramos
peso_deseado = 68  # Peso deseado en kilogramos
deficit_calorico_diario = 500  # Déficit calórico diarias en calorías
kilo = 7700 #calorias necesarias para llegar a perder un kilo

def calcular_tiempo_para_alcanzar_peso_deseado(peso_actual, peso_deseado, deficit_calorico_diario):
    if deficit_calorico_diario <= 0:
        raise ValueError("El déficit calórico semanal debe ser mayor que cero")
    calorias_totales_perder = (peso_actual - peso_deseado)*kilo
    dias = calorias_totales_perder/deficit_calorico_diario
    return dias
 
tiempo_necesario = calcular_tiempo_para_alcanzar_peso_deseado(peso_actual, peso_deseado, deficit_calorico_diario)
print(f"Se tardarán aproximadamente {tiempo_necesario:.2f} dias en alcanzar el peso deseado.")

