/*
9. Mayor entre tres números
Pide al usuario tres números y muestra el mayor de ellos.
*/

using System;

namespace MAYOR3
{
    class MAYOR3
    {
        static void Main(string[] args)
        {
            // Entrada de datos
            Console.Write("Ingresa el primer número: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Ingresa el segundo número: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Ingresa el tercer número: ");
            int num3 = int.Parse(Console.ReadLine());

            // Cuerpo
            if (num1 >= num2 && num1 >= num3)
            {
                Console.WriteLine("El mayor es: " + num1);
            }
            else if (num2 >= num1 && num2 >= num3)
            {
                Console.WriteLine("El mayor es: " + num2);
            }
            else
            {
                Console.WriteLine("El mayor es: " + num3);
            }
        }
    }
}
