/*
19. Conversión de horas a turnos
0-5   -> Madrugada
6-11  -> Mañana
12-17 -> Tarde
18-23 -> Noche
*/

using System;

namespace TURNOS
{
    class TURNOS
    {
        static void Main(string[] args)
        {
            // Entrada
            Console.Write("Ingrese la hora (0-23): ");
            int hora = int.Parse(Console.ReadLine());

            // Cuerpo
            if (hora >= 0 && hora <= 23)
            {
                if (hora >= 0 && hora <= 5)
                {
                    Console.WriteLine("Madrugada");
                }
                else if (hora >= 6 && hora <= 11)
                {
                    Console.WriteLine("Mañana");
                }
                else if (hora >= 12 && hora <= 17)
                {
                    Console.WriteLine("Tarde");
                }
                else
                {
                    Console.WriteLine("Noche");
                }
            }
            else
            {
                Console.WriteLine("Hora fuera de rango.");
            }
        }
    }
}
