# TAREA 2.2: Conversión de algoritmos iterativos a recursivos

## 1. Descripción del proyecto

Este proyecto consiste en implementar y comparar diferentes algoritmos utilizando dos formas de programación: la iterativa y la recursiva.

Se desarrollaron cinco ejercicios en lenguaje C# para comprender cómo funciona la recursividad, identificar sus casos base y casos recursivos, y observar las diferencias entre ambas implementaciones.

## 2. Objetivo

Comprender el funcionamiento de la recursividad mediante la conversión de algoritmos iterativos a recursivos, identificando las condiciones necesarias para detener las llamadas y evitando que se produzcan llamadas infinitas.

## 3. Tecnologías utilizadas

- Lenguaje de programación: C#.
- Plataforma: .NET.
- Entorno de desarrollo: Visual Studio.
- Tipo de aplicación: Consola.
- Estructura de programación: Métodos, ciclos y recursividad.

## 4. Ejercicios implementados

### 1. Factorial

Se calcula el factorial de un número mediante una versión iterativa y otra recursiva.

- Caso base: cuando el número es 0 o 1, el resultado es 1.
- Caso recursivo: se multiplica el número actual por el factorial del número anterior.

También se incluye una traza que muestra cómo se realizan las llamadas y cómo regresan los resultados.

### 2. Fibonacci

Se calcula la secuencia de Fibonacci utilizando dos métodos.

- Caso base: Fibonacci(0) = 0 y Fibonacci(1) = 1.
- Caso recursivo: se suman los dos valores anteriores.

Se muestra el resultado de Fibonacci(10) y la secuencia completa desde 0 hasta 10.

### 3. Torres de Hanoi

Se resuelve el problema de las Torres de Hanoi utilizando recursividad con tres discos.

- Caso base: cuando no quedan discos por mover, el proceso termina.
- Caso recursivo: se mueven los discos a una torre auxiliar, después se mueve el disco principal y finalmente se trasladan los discos restantes al destino.

El programa muestra los movimientos realizados y el total de movimientos. Para tres discos se necesitan siete movimientos.

### 4. Suma de un arreglo

Se calcula la suma de todos los elementos de un arreglo utilizando una versión iterativa y otra recursiva.

- Caso base: cuando el índice llega al final del arreglo, se devuelve 0.
- Caso recursivo: se suma el elemento actual con el resultado de la siguiente llamada.

Se utiliza el arreglo: 4, 8, 15, 16, 23 y 42.

### 5. Búsqueda lineal

Se busca un número dentro de un arreglo mediante una búsqueda iterativa y otra recursiva.

- Caso base 1: cuando se llega al final del arreglo sin encontrar el elemento, se devuelve -1.
- Caso base 2: cuando se encuentra el número buscado, se devuelve su posición.
- Caso recursivo: se continúa buscando en la siguiente posición.

Se realizan pruebas buscando el número 23 y el número 99.

## 5. Organización del código

El programa está organizado dentro de una clase estática llamada `Tarea22`, perteneciente al espacio de nombres `EstructurasDeDatos`.

El método principal de la actividad es:

`Ejecutar()`

Este método muestra los resultados de los cinco ejercicios y llama a los métodos correspondientes para realizar cada operación.

## 6. ¿Cómo ejecutar el programa?

1. Abrir el proyecto en Visual Studio.
2. Verificar que esté configurado como una aplicación de consola de C#.
3. Comprobar que el archivo `Tarea22.cs` esté incluido en el proyecto.
4. Desde `Program.cs`, llamar al método:

```csharp
Tarea22.Ejecutar();
```

5. Ejecutar el proyecto con Ctrl + F5 o F5.

## 7. Resultados esperados

Al ejecutar el programa se mostrarán:

- El resultado del factorial iterativo y recursivo.
- La traza de llamadas del factorial.
- Los resultados y la secuencia de Fibonacci.
- Los siete movimientos de las Torres de Hanoi.
- La suma iterativa y recursiva del arreglo.
- Los resultados de las búsquedas lineal iterativa y recursiva.

## 8. Conclusión

Con esta actividad se comprende que un mismo problema puede resolverse mediante ciclos o mediante recursividad. La recursividad permite dividir un problema en partes más pequeñas hasta llegar a una condición de terminación llamada caso base.

También se observa que cada algoritmo necesita una condición adecuada para detener sus llamadas y evitar procesos infinitos. Comparar ambas implementaciones ayuda a comprender mejor su funcionamiento y aplicación en la programación.

---

**Actividad:** Tarea 2.2 – Conversión de algoritmos iterativos a recursivos.

**Lenguaje:** C#.

**Tema:** Estructuras de datos y recursividad.
