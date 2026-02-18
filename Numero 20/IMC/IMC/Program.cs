/*
20. Clasificación de IMC
IMC = peso / (altura * altura)
*/

using System;

namespace IMC
{
    class IMC
    {
        static void Main(string[] args)
        {
            // Entrada de datos
            Console.Write("Ingrese su peso en kg: ");
            double peso = double.Parse(Console.ReadLine());

            Console.Write("Ingrese su altura en metros: ");
            double altura = double.Parse(Console.ReadLine());

            // Proceso
            double imc = peso / (altura * altura);

            Console.WriteLine("Su IMC es: " + imc);

            // Clasificación
            if (imc < 18.5)
            {
                Console.WriteLine("Bajo peso.");
            }
            else if (imc >= 18.5 && imc <= 24.9)
            {
                Console.WriteLine("Normal.");
            }
            else if (imc >= 25 && imc <= 29.9)
            {
                Console.WriteLine("Sobrepeso.");
            }
            else
            {
                Console.WriteLine("Obesidad.");
            }
        }
    }
}
