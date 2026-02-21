/**
 * 05_asincronismo.js
 * Promesas y Async / Await
 */

// 1. Promesas (Promises)
// Representan un valor que puede estar disponible ahora, en el futuro o nunca.
const obtenerDatos = new Promise((resolve, reject) => {
    setTimeout(() => {
        let exito = true;
        if (exito) {
            resolve({ usuario: 'Alex', id: 1 });
        } else {
            reject('Error al obtener datos');
        }
    }, 1500); // Simula una petición de 1.5s
});

// Consumir la promesa
obtenerDatos
    .then((datos) => {
        console.log('Datos recibidos:', datos);
    })
    .catch((error) => {
        console.error(error);
    })
    .finally(() => {
        console.log('Operación terminada');
    });

// 2. Fetch API (Ejemplo real de petición - Promesas nativas)
/*
fetch('https://jsonplaceholder.typicode.com/users/1')
    .then(respuesta => respuesta.json()) // convierte a objeto js
    .then(data => console.log("Usuario desde API:", data.name))
    .catch(error => console.error('Error de red:', error));
*/

// 3. Async / Await (Azúcar sintáctico sobre promesas, más legible)
async function solicitarUsuario() {
    try {
        console.log('Obteniendo información...');
        // Simulando llamada
        const user = await obtenerDatos;
        console.log('Información lista:', user);

        // Petición real:
        // const response = await fetch('https://jsonplaceholder.typicode.com/users/1');
        // const data = await response.json();
        // console.log(data);
    } catch (error) {
        console.error('Ocurrió un fallo:', error);
    }
}

solicitarUsuario();
