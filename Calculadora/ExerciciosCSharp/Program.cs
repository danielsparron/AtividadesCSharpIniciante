using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciciosCSharp
{
    internal class Program
    {
        public static void Calculdora()
        {
            Console.Write("Digite um numero para fazer uma operacão matemática: ");
            double n1 = double.Parse(Console.ReadLine());
            Console.Write("Digite um outro numero para fazer uma operacão matemática: ");
            double n2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Por favor, digite uma dessas opções abaixo: ");
            Console.WriteLine("1 - Somar, 2 - Subtrair, 3 - Multiplicar, 4 - Dividir, 5 - Resto da Divisão, 6 - Sair");
            int entradaCalculadora = int.Parse(Console.ReadLine());

            switch (entradaCalculadora)
            {
                case 1:
                    Console.WriteLine($"A soma de {n1} + {n2} é igual a {n1 + n2}");
                    break;
                case 2:
                    Console.WriteLine($"A soma de {n1} - {n2} é igual a {n1 - n2}");
                    break;
                case 3:
                    Console.WriteLine($"A soma de {n1} * {n2} é igual a {n1 * n2}");
                    break;
                case 4:
                    Console.WriteLine($"A soma de {n1} / {n2} é igual a {n1 / n2}");
                    break;
                case 5:
                    Console.WriteLine($"A soma de {n1} % {n2} é igual a {n1 % n2}");
                    break;
                case 6:
                    Console.WriteLine("Saindo da calculadora...");
                    return; 
            }
            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            Calculdora();
        }
    }
}
