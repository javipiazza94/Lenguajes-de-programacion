from email.message import EmailMessage
import os
import ssl
import smtplib

#Creamos las variables para enviar la info
email_emisor = 'javipiazza94@gmail.com'
#os.environ.get('EMAIL_GOOGLE')
email_contrasena = 'gozs jwqt guek cvgg'
email_receptor = 'javipiazza94@gmail.com'
asunto = 'prueba correo'
cuerpo = """
Esta es una prueba de correo electronico
Probando google mail en Python
"""

#Instanciamos la clase y añadimos las variables
m = EmailMessage()
m['From'] = email_emisor
m['To'] = email_receptor
m['Subject'] = asunto
m.set_content(cuerpo)

#Añadimos seguridad
contexto = ssl.create_default_context()

#Nos logueamos y enviamos el correo
with smtplib.SMTP_SSL('smtp.gmail.com', 465, context=contexto) as smtp: #servidor, correo y ssl
    smtp.login(email_emisor, email_contrasena)
    smtp.sendmail(email_emisor, email_receptor, m.as_string())


