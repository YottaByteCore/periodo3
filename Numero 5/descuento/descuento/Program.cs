/*
 5. Descuento por edad
Un cine ofrece un descuento del 50% a personas mayores de 60 años. Solicita la
edad del usuario y determina si aplica para el descuento.
*/

using System;

namespace DescuentoCine
{
    class DescuentoCine
    {
        static void Main(string[] args)
        {
            // Entrada de usuario
            Console.Write("Ingresa tu edad: ");
            int edad = int.Parse(Console.ReadLine());

            // Proceso
            if (edad > 0 && edad <= 120)
            {
                if (edad >= 60)
                {
                    Console.WriteLine("Aplicas para el descuento del 50%.");
                }
                else
                {
                    Console.WriteLine("No aplicas para el descuento.");
                }
            }
            else
            {
                Console.WriteLine("Edad fuera de rango.");
            }
        }
    }
}
