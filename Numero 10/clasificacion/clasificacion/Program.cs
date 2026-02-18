/*
10. Clasificación de ángulos
Solicita al usuario el valor de un ángulo en grados y determina si es:
agudo (<90), recto (90), obtuso (>90 y <180) o llano (180).
*/

using System;

namespace ANGULOS
{
    class ANGULOS
    {
        static void Main(string[] args)
        {
            // Entrada de usuario
            Console.Write("Ingrese el ángulo en grados: ");
            int angulo = int.Parse(Console.ReadLine());

            // Cuerpo
            if (angulo > 0 && angulo <= 180)
            {
                if (angulo < 90)
                {
                    Console.WriteLine("Ángulo agudo.");
                }
                else if (angulo == 90)
                {
                    Console.WriteLine("Ángulo recto.");
                }
                else if (angulo > 90 && angulo < 180)
                {
                    Console.WriteLine("Ángulo obtuso.");
                }
                else
                {
                    Console.WriteLine("Ángulo llano.");
                }
            }
            else
            {
                Console.WriteLine("Ángulo fuera de rango.");
            }
        }
    }
}
