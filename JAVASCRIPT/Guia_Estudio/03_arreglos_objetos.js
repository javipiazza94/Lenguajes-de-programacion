/**
 * 03_arreglos_objetos.js
 * Colecciones y estructuras de datos
 */

// 1. ARREGLOS (Arrays)
const numeros = [1, 2, 3, 4, 5];
const frutas = ['manzana', 'pera', 'plátano'];

// Métodos básicos de Arrays
frutas.push('naranja'); // Añadir al final
frutas.pop(); // Eliminar el último
frutas.unshift('fresa'); // Añadir al inicio
frutas.shift(); // Eliminar el primero

// Métodos funcionales de Arrays (muy importantes)
// - map: Transforma cada elemento
const dobles = numeros.map(num => num * 2);

// - filter: Filtra según condición
const pares = numeros.filter(num => num % 2 === 0);

// - reduce: Reduce el array a un solo valor
const suma = numeros.reduce((acumulador, num) => acumulador + num, 0);

// - para recorrer
frutas.forEach(fruta => console.log(fruta));

// 2. OBJETOS (Objects)
const persona = {
    nombre: 'Ana',
    edad: 25,
    habilidades: ['JS', 'HTML', 'CSS'],
    saludar() {
        console.log(`Hola, soy ${this.nombre}`);
    }
};

// Acceder a propiedades
console.log(persona.nombre); // 'Ana'
console.log(persona['edad']); // 25
persona.saludar();

// 3. Destructuración (ES6)
const { nombre, edad } = persona;
const [primeraFruta, segundaFruta] = frutas;

// 4. Spread Operator (Expandir)
const numerosNuevos = [...numeros, 6, 7, 8];
const personaActualizada = { ...persona, ciudad: 'Madrid' };
