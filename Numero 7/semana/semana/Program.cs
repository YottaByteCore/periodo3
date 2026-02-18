/*
 7. Día de la semana
Escribe un programa que solicite un número del 1 al 7 y muestre el día de la
semana correspondiente (1 es lunes, 7 es domingo).
*/


using System;

namespace DIASEMANA
{
    class DIASEMANA
    {
        static void Main(string[] args)
        {
            // Solicitar número
            Console.Write("Ingrese un número del 1 al 7: ");
            int numero = int.Parse(Console.ReadLine());

            // Cuerpo
            if (numero >= 1 && numero <= 7)
            {
                if (numero == 1)
                    Console.WriteLine("Lunes");
                else if (numero == 2)
                    Console.WriteLine("Martes");
                else if (numero == 3)
                    Console.WriteLine("Miércoles");
                else if (numero == 4)
                    Console.WriteLine("Jueves");
                else if (numero == 5)
                    Console.WriteLine("Viernes");
                else if (numero == 6)
                    Console.WriteLine("Sábado");
                else
                    Console.WriteLine("Domingo");
            }
            else
            {
                Console.WriteLine("Número fuera de rango.");
            }
        }
    }
}
