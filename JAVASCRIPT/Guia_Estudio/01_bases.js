/**
 * 01_bases.js
 * Conceptos fundamentales de JavaScript.
 * 
 * 1. Declaración de variables:
 * - var: Variable con scope de función (antiguo, no recomendado).
 * - let: Variable con scope de bloque (recomendado).
 * - const: Constante con scope de bloque.
 */

let nombre = 'Juan'; 
const edad = 30; // No se puede reasignar

/**
 * 2. Operadores básicos:
 * - Aritméticos: +, -, *, /, % (módulo), ** (exponente)
 * - Comparación: == (igual valor), === (igual valor y tipo), !=, !==, >, <, >=, <=
 * - Lógicos: && (AND), || (OR), ! (NOT)
 */

if (edad >= 18 && nombre === 'Juan') {
    console.log('Mayor de edad y se llama Juan');
}

/**
 * 3. Estructuras de Control:
 * - if / else if / else
 * - switch
 * - for (bucles)
 * - while / do while
 */

// Bucle for
for (let i = 0; i < 5; i++) {
    console.log("Iteración número:", i);
}

// Switch
let dia = 'Lunes';
switch (dia) {
    case 'Lunes':
        console.log('Inicio de semana');
        break;
    default:
        console.log('Otro día');
}
