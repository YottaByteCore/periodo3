/*
  3. Mayor de edad
Solicita la edad de una persona e imprime si es mayor o menor de edad (mayor de
18 años).
*/

using System;

namespace mayordeedad
{
    class mayordeedad
    {
        static void Main(string[] args)
        {
            // Entrada de Usuario
            Console.Write("Ingresa tu edad: ");
            int edad = int.Parse(Console.ReadLine());
        
            // Cuerpo
            if (edad > 0 && edad <= 120)
            {
                if (edad >= 18)
                {
                    Console.WriteLine("Eres mayor de edad.");
                }
                else
                {
                    Console.WriteLine("Eres menor de edad.");
                }
            }
            else
            {
                Console.WriteLine("Valores fuera de rango.");
            }

        }
    }
}
