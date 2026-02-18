/*
2.Número par o impar
Pide al usuario que ingrese un número entero y determina si es par o impar
*/
using System;

//Pedir valor al Usuario
Console.Write("Ingrese un valor: ");
int valor = int.Parse(Console.ReadLine());

// Cuerpo
if (valor >= 0)
{
    if (valor % 2 == 0)
    {
        Console.WriteLine("El valor " + valor + " es par.");
    }
    else
    {
        Console.WriteLine("El valor " + valor + " es impar.");
    }
}
else
{
    Console.WriteLine("El valor es invalido");
}