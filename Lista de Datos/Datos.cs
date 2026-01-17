using System;
using System.Collections.Generic;

class Lista
{
    // Lista interna de números
    private List<int> datos = new List<int>();

    // Método para agregar números
    public void Agregar(int valor)
    {
        datos.Add(valor);
    }

    // Método de búsqueda
    public int Buscar(int valorBuscado)
    {
        int contador = 0;

        // Recorre toda la lista
        foreach (int dato in datos)
        {
            if (dato == valorBuscado)
            {
                contador++;
            }
        }

        // Si no se encontró el dato
        if (contador == 0)
        {
            Console.WriteLine("El dato no fue encontrado.");
        }

        return contador;
    }
}

class Program
{
    static void Main()
    {
        Lista lista = new Lista();

        // Agregamos valores de ejemplo
        lista.Agregar(10);
        lista.Agregar(5);
        lista.Agregar(3);
        lista.Agregar(10);
        lista.Agregar(7);
        lista.Agregar(10);

        Console.Write("Ingrese el número a buscar: ");

        int.TryParse(Console.ReadLine(), out int valor);

        int resultado = lista.Buscar(valor);

        Console.WriteLine($"El número aparece {resultado} veces.");
    }
}
