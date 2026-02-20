from pathlib import Path

#Obtener directorio actual:
Path.cwd()

#Listar contenido en directorio:
lista_contenido = list(Path().iterdir())
print(lista_contenido)

#Crear un directorio:
Path('Carpeta_pruebas').mkdir()
Path('Carpeta_pruebas').mkdir(exist_ok=True)

#Renombrar un archivo:
current_path = Path('Pruebas')
target_path = Path('Carpeta_pruebas')
Path.rename(current_path, target_path)
    
#Revisar archivo existente:
check_path = Path('Dataset')
print(check_path.exists()) # True/False

#Metadata:
path = Path('Path/path.py"')
print(path.parts)
print(path.name)
print(path.stem)
print(path.suffix)

