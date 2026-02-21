/**
 * 04_dom.js
 * Manipulación del Modelo de Objetos del Documento
 */

// 1. Seleccionar elementos
const titulo = document.getElementById('titulo'); // Por ID
const parrafos = document.getElementsByClassName('texto'); // Por Clase
const divs = document.getElementsByTagName('div'); // Por Etiqueta
const boton = document.querySelector('.btn-primary'); // CSS Selector (solo el primero)
const items = document.querySelectorAll('li.item'); // CSS Selector (todos, NodeList)

// 2. Manipular Contenido
if (titulo) {
    titulo.textContent = 'Nuevo Título desde JS';
    titulo.innerHTML = 'Nuevo <strong>Título</strong>';
}

// 3. Modificar Estilos y Clases
if (boton) {
    boton.style.backgroundColor = 'red'; // Inline CSS
    boton.classList.add('activo'); // Añadir clase CSS
    boton.classList.remove('oculto'); // Eliminar clase
    boton.classList.toggle('dark-mode'); // Alternar clase
}

// 4. Eventos
// La forma moderna y recomendada de manejar eventos
const miBoton = document.getElementById('miBoton');
if (miBoton) {
    miBoton.addEventListener('click', (event) => {
        event.preventDefault(); // Prevenir el comportamiento por defecto (ej. forms o links)
        console.log('¡Botón clickeado!', event.target);
    });
}

// 5. Crear e Insertar Elementos
const nuevoElemento = document.createElement('p');
nuevoElemento.textContent = 'Soy un párrafo dinámico';
document.body.appendChild(nuevoElemento); // Insertar al final del body
