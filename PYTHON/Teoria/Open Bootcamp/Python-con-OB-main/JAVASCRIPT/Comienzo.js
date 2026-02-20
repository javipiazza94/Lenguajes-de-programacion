console.log("Hola mundo")

/*
    VALORES Y TIPOS

        PRIMITIVOS
            String --> "Texto"
            Number --> 33
            Booleano --> true/false
            undefined
        COLECCIONES
            Array -->[]
            Object --> {} JSON se baso en esto
    */

//Asignar valores a variables

let nombre = "Alonso"
const numero = 33
let frutas = ["Aston Martin", true, [33, "Tercer Mundial"]]
frutas[3] //Acceder al array
const estudiante = {
    nombre: "Pepe",
    edad: 23,
    curso: "FullStack"
}

//Estructuras de control de flujo
    //Condicionales
        if (true){
            //codigo
        }
    //iteradores
        for(let inicializacion = 0; inicializacion<10; inicializacion++){
            //codigo
        }

//Operadores
    //Asignacion =
    //Aritmeticos + -/ *
    //Comparacion < > >= => ==
    //Logicos && || !=

//FUNCIONES
        function añadirEstudiante(nombre, edad, bootcamp){
            estudiante.push({
                nombre: nombre,
                edad: edad,
                curso: bootcamp
            })
        }
