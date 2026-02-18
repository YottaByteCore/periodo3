/*
 4. Múltiplo de 5
Escribe un programa que pida un número y determine si es múltiplo de 5
*/

using System;

namespace MultiploDe5
{
    class MultiploDe5
    {
        static void Main(string[] args)
        {
            // Entrada de usuario
            Console.Write("Ingresa un número: ");
            int numero = int.Parse(Console.ReadLine());

            // Proceso
            if (numero % 5 == 0)
            {
                Console.WriteLine("El número es múltiplo de 5.");
            }
            else
            {
                Console.WriteLine("El número NO es múltiplo de 5.");
            }
        }
    }
}