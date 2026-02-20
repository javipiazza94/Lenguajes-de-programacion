import pywhatkit

#Enviar mensaje a un contacto:
# sintaxis: numero con codigo, mensaje, hora y minutos
pywhatkit.sendwhatmsg('+34 646 96 66 44', 'The Wall', 20, 56)
print("Enviado satisfactoriamente")

#Enviar mensaje a un grupo:
# sintaxis: id de grupo, mensaje, hora y minutos
#pywhatkit.sendwhatmsg_to_group('Ej3moJ0sqhQC5UiQGPULnb', 'Estoy probando Scripts de Python a las 3 de la mañana como buen autista', 2, 59)

"""
#Enviar mensaje a un contacto y cerrar tab luego de 2 segundos:
# sintaxis: mismos parámetros y wait_time, tab_close and close_time
pywhatkit.sendwhatmsg("+1xxxxxxx", "Mensaje 2", 18, 55, 15, True, 2)
"""



