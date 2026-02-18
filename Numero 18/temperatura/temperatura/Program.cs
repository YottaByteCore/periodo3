/*
18. Evaluación de temperatura
*/

using System;

namespace TEMPERATURA
{
    class TEMPERATURA
    {
        static void Main(string[] args)
        {
            // Entrada
            Console.Write("Ingrese la temperatura en °C: ");
            int temp = int.Parse(Console.ReadLine());

            // Cuerpo
            if (temp < 0)
            {
                Console.WriteLine("Hace mucho frío");
            }
            else if (temp >= 0 && temp <= 20)
            {
                Console.WriteLine("Clima fresco");
            }
            else if (temp >= 21 && temp <= 30)
            {
                Console.WriteLine("Clima agradable");
            }
            else
            {
                Console.WriteLine("Hace mucho calor");
            }
        }
    }
}
