/*
8. Número mayor entre dos
Pide al usuario que ingrese dos números y determina cuál es el mayor o si son iguales.
*/

using System;

namespace MAYOR
{
    class MAYOR
    {
        static void Main(string[] args)
        {
            // Valores del usuario
            Console.Write("Ingresa valor 1: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Ingresa valor 2: ");
            int num2 = int.Parse(Console.ReadLine());

            // Cuerpo
            if (num1 > num2)
            {
                Console.WriteLine("El valor " + num1 + " es mayor que " + num2 + ".");
            }
            else if (num2 > num1)
            {
                Console.WriteLine("El valor " + num2 + " es mayor que " + num1 + ".");
            }
            else
            {
                Console.WriteLine("Ambos valores son iguales.");
            }
        }
    }
}
