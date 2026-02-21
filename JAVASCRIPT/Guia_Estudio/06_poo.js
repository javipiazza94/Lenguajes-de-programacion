/**
 * 06_poo.js
 * Programación Orientada a Objetos en JavaScript (ES6 Clases)
 */

class Persona {
    constructor(nombre, edad) {
        this.nombre = nombre;
        this.edad = edad;
    }

    saludar() {
        console.log(`Hola, me llamo ${this.nombre} y tengo ${this.edad} años.`);
    }
}

// Herencia
class Desarrollador extends Persona {
    constructor(nombre, edad, lenguaje) {
        super(nombre, edad); // Llama al constructor padre
        this.lenguaje = lenguaje;
    }

    programar() {
        console.log(`${this.nombre} está programando en ${this.lenguaje}.`);
    }

    // Sobrescritura de método
    saludar() {
        console.log(`Hola, soy Dev. Me llamo ${this.nombre}.`);
    }
}

// Instanciar objetos
const juan = new Persona('Juan', 30);
const ana = new Desarrollador('Ana', 25, 'JavaScript');

juan.saludar();
ana.saludar();
ana.programar();
