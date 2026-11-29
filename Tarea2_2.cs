namespace EstructurasDeDatos;

/// <summary>
/// Tarea 2.2: Catálogo de ejercicios, conversión de iterativo a recursivo.
/// Cada ejercicio documenta su CASO BASE y su CASO RECURSIVO.
/// </summary>
public static class Tarea22
{
    public static void Ejecutar()
    {
        Console.WriteLine("\n=== TAREA 2.2: ITERATIVO -> RECURSIVO ===");

        // 1. Factorial
        Console.WriteLine("\n[1] Factorial");
        Console.WriteLine($"Iterativo 5! = {FactorialIter(5)} | Recursivo 5! = {FactorialRec(5)}");
        Console.WriteLine("Prueba de escritorio (traza) de 4!:");
        FactorialTraza(4, 0);

        // 2. Fibonacci
        Console.WriteLine("\n[2] Fibonacci");
        Console.WriteLine($"Iterativo fib(10) = {FibonacciIter(10)} | Recursivo fib(10) = {FibonacciRec(10)}");
        Console.WriteLine($"Serie recursiva (0..10): {string.Join(", ", Enumerable.Range(0, 11).Select(FibonacciRec))}");

        // 3. Torres de Hanoi
        Console.WriteLine("\n[3] Torres de Hanoi (3 discos)");
        int movs = Hanoi(3, 'A', 'C', 'B');
        Console.WriteLine($"Total de movimientos: {movs} (mínimo teórico 2^3 - 1 = 7)");

        // 4. Suma de arreglo
        Console.WriteLine("\n[4] Suma de arreglo");
        int[] arr = { 4, 8, 15, 16, 23, 42 };
        Console.WriteLine($"Arreglo: [{string.Join(", ", arr)}]");
        Console.WriteLine($"Iterativo = {SumaIter(arr)} | Recursivo = {SumaRec(arr, 0)}");

        // 5. Búsqueda lineal
        Console.WriteLine("\n[5] Búsqueda lineal");
        Console.WriteLine($"Iterativa: 23 está en índice {BusquedaIter(arr, 23)}");
        Console.WriteLine($"Recursiva: 23 está en índice {BusquedaRec(arr, 23, 0)}");
        Console.WriteLine($"Recursiva: 99 está en índice {BusquedaRec(arr, 99, 0)} (-1 = no existe)");
    }

    // ---------------- 1. FACTORIAL ----------------
    public static long FactorialIter(int n)
    {
        long resultado = 1;
        for (int i = 2; i <= n; i++) resultado *= i;
        return resultado;
    }

    public static long FactorialRec(int n)
    {
        if (n <= 1) return 1;            // CASO BASE: 0! = 1! = 1
        return n * FactorialRec(n - 1);  // CASO RECURSIVO: n! = n * (n-1)!
    }

    private static long FactorialTraza(int n, int nivel)
    {
        string sangria = new string(' ', nivel * 3);
        Console.WriteLine($"{sangria}Factorial({n}) llamado");
        long resultado;
        if (n <= 1) resultado = 1;
        else resultado = n * FactorialTraza(n - 1, nivel + 1);
        Console.WriteLine($"{sangria}Factorial({n}) devuelve {resultado}");
        return resultado;
    }

    // ---------------- 2. FIBONACCI ----------------
    public static long FibonacciIter(int n)
    {
        if (n < 2) return n;
        long anterior = 0, actual = 1;
        for (int i = 2; i <= n; i++)
        {
            long siguiente = anterior + actual;
            anterior = actual;
            actual = siguiente;
        }
        return actual;
    }

    public static long FibonacciRec(int n)
    {
        if (n < 2) return n;                         // CASO BASE: fib(0)=0, fib(1)=1
        return FibonacciRec(n - 1) + FibonacciRec(n - 2); // CASO RECURSIVO
    }

    // ---------------- 3. TORRES DE HANOI ----------------
    // Devuelve el número de movimientos realizados.
    public static int Hanoi(int discos, char origen, char destino, char auxiliar)
    {
        if (discos == 0) return 0;                   // CASO BASE: sin discos no hay nada que mover
        int movs = Hanoi(discos - 1, origen, auxiliar, destino);   // CASO RECURSIVO: mover n-1 al auxiliar
        Console.WriteLine($"Mover disco {discos} de {origen} a {destino}");
        movs++;
        movs += Hanoi(discos - 1, auxiliar, destino, origen);      // mover n-1 desde el auxiliar al destino
        return movs;
    }

    // ---------------- 4. SUMA DE ARREGLO ----------------
    public static int SumaIter(int[] a)
    {
        int suma = 0;
        foreach (int x in a) suma += x;
        return suma;
    }

    public static int SumaRec(int[] a, int i)
    {
        if (i >= a.Length) return 0;                 // CASO BASE: ya no quedan elementos
        return a[i] + SumaRec(a, i + 1);             // CASO RECURSIVO: elemento actual + suma del resto
    }

    // ---------------- 5. BÚSQUEDA LINEAL ----------------
    public static int BusquedaIter(int[] a, int objetivo)
    {
        for (int i = 0; i < a.Length; i++)
            if (a[i] == objetivo) return i;
        return -1;
    }

    public static int BusquedaRec(int[] a, int objetivo, int i)
    {
        if (i >= a.Length) return -1;                // CASO BASE 1: se agotó el arreglo
        if (a[i] == objetivo) return i;              // CASO BASE 2: elemento encontrado
        return BusquedaRec(a, objetivo, i + 1);      // CASO RECURSIVO: seguir con la siguiente posición
    }
}
