# Bases de Datos SQL / Bases-de-Datos_SQL

Este repositorio contiene apuntes, ejercicios prácticos, esquemas y recursos para el aprendizaje y práctica de Bases de Datos SQL. Recientemente, su estructura ha sido optimizada para facilitar la navegación y el aprendizaje estructurado.

## Estructura del Repositorio

El contenido se divide en las siguientes carpetas principales:

### `Apuntes/`
Contiene toda la teoría y material de estudio dividido en subcarpetas:
- **`Curso_SQL/`**: Archivos PDF y presentaciones numeradas correspondientes a las lecciones secuenciales del curso (Desde conceptos básicos de BBDD hasta consultas avanzadas, DDL, DML y DCL).
- **`Guias_y_Recursos/`**: Documentación complementaria, guías de instalación (MySQL, MySQL Workbench), gestión de privilegios y hojas de referencia rápidas.
- **`Certificados/`**: Certificado(s) de finalización del curso.

### `BBDD/`
Contiene los scripts de creación (schemas) y populación (data) de diferentes bases de datos utilizadas para prácticas:
- **Sakila**: Base de datos de ejemplo estándar de MySQL (alquiler de películas).
- **Netflix**: Base de datos con información de títulos y contenido simulado.
- **BibliotecaDB / EmpresaDB**: Modelos relacionales prácticos.

### `Diseño de bases de datos/`
Directorio enfocado en el modelado y diseño Relacional / Entidad-Relación:
- Diagramas en diferentes formatos (`.dia`, `.mwb` de MySQL Workbench).
- Ejemplos de diagramas de diversos casos de uso prácticos (Ajedrez, Dietas, revistas, etc.).
- Exportaciones en texto de la estructura de las tablas resultantes del diseño.

### `Ejercicios/`
Scripts SQL (con extensión `.sql`) con la resolución de ejercicios prácticos, consultas, creación de tablas, y vistas (CTE) basados en los esquemas proporcionados en `BBDD/`. Ejemplos de consultas en esquema HR (`SCOTT.sql`), solución de proyectos, y subconsultas.

### `Imagenes/`
Recursos visuales e infografías sobre conceptos fundamentales de bases de datos: SQLite, Tipos de motores (SQL vs NoSQL), SINTAXIS básica, modelo CRUD y teoría.

## Uso

1. **Teoría**: Se recomienda iniciar leyendo los PDFs ubicados en `Apuntes/Curso_SQL/` en orden numérico.
2. **Práctica**: Ejecutar los scripts de `BBDD/` en tu gestor de base de datos preferido (ej: MySQL Workbench) para crear los entornos locales. Posteriormente, resolver o revisar los scripts de la carpeta `Ejercicios/`.
3. **Diseño**: Los modelos lógicos de base de datos y diagramas E-R pueden visualizarse o editarse usando herramientas como Dia, MySQL Workbench u otros visores UML compatibles en la carpeta `Diseño de bases de datos/`.
