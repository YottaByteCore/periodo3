/* 
 *6. Calificación aprobatoria
Solicita la calificación de un estudiante (0-100) y determina si aprobó (mínimo 60) o
reprobó.
*/

using System;

namespace CALIFICACION
{
    class CALIFICACION
    {
        static void Main(string[] args)
        {
            // Solicitar calificación
            Console.Write("Ingrese la calificación: ");
            int nota = int.Parse(Console.ReadLine());

            // Cuerpo
            if (nota >= 0 && nota <= 100)
            {
                if (nota >= 60)
                {
                    Console.WriteLine("Aprobó.");
                }
                else
                {
                    Console.WriteLine("Reprobó.");
                }
            }
            else
            {
                Console.WriteLine("Calificación fuera de rango.");
            }
        }
    }
}
