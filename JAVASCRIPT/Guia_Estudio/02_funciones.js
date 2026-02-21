/**
 * 02_funciones.js
 * Funciones en JavaScript
 */

// 1. Declaración Clásica
function saludar(nombre) {
    return 'Hola, ' + nombre;
}

// 2. Expresión de Función (Función Anónima)
const despedir = function (nombre) {
    return 'Adiós, ' + nombre;
};

// 3. Arrow Functions (ES6)
const multiplicar = (a, b) => a * b;

// Si solo tiene un parámetro, se pueden omitir paréntesis
const cuadrado = x => x * x;

// Si tiene más lógica, usa llaves y el return explícito
const dividir = (a, b) => {
    if (b === 0) return 'Error';
    return a / b;
};

// 4. Parámetros por defecto
function presentar(nombre = 'Visitante') {
    console.log(`Hola, me llamo ${nombre}`); // Template string
}

presentar(); // Hola, me llamo Visitante
presentar('Carlos'); // Hola, me llamo Carlos

// 5. Callbacks (Funciones pasadas como argumentos)
function procesarDato(dato, callback) {
    let resultado = dato * 2;
    callback(resultado);
}
procesarDato(5, (res) => console.log("Resultado final:", res));
