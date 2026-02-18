/*
  1. Número positivo, negativo o cero
Escribe un programa que solicite un número al usuario y determine si es positivo,
negativo o cero.
*/

using System;

// Entrada de Datos
Console.Write("Ingra un numero: ");
int numero = int.Parse(Console.ReadLine());

// Cuerpo
if (numero > 0)
{
    Console.WriteLine("El valor " + numero + " es positivo");
}
else if (numero < 0)
{
    Console.WriteLine("El valor " + numero + " es negativo");
}
else
{
    Console.WriteLine("El valor " + numero + " es igual a cero");
}