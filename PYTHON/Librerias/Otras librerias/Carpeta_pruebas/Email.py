import smtplib
import ssl
from email.message import EmailMessage

#Fijar variables:
email_sender = 'escribe-emisor-aqui'
email_password = 'escribe-contraseña-aqui'
email_receiver = 'escribe-receptor-aqui'
subject = 'Revisa este video'
body = """
Acabo de publicar un nuevo video en YouTube
"""
#Enviar email:
em = EmailMessage()
em['From'] = email_sender
em['To'] = email_receiver
em['Subject'] = subject
em.set_content(body)
context = ssl.create_default_context()
with smtplib.SMTP_SSL('smtp.gmail.com', 465, context=context) as smtp:
    smtp.login(email_sender, email_password)
    smtp.sendmail(email_sender, email_receiver, em.as_string())