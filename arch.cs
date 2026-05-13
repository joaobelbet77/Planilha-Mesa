using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class vitor
    {

        class Program
        {
            static void Main()

            {
                int numero = 5;
                int soma = 0;

                Console.WriteLine("Teste de Mesa - Soma de 1 ate " + numero);
                Console.WriteLine("----------------------------------");
                Console.WriteLine("i\tSoma antes\tSoma depois");
                Console.WriteLine("----------------------------------");

                for (int i = 1; i <= numero; i++)
                {
                    int somaAntes = soma;
                    soma = soma + i;

                    Console.WriteLine($"{i}\t{somaAntes}\t\t{soma}");
                }

                Console.WriteLine("----------------------------------");
                Console.WriteLine("Resultado final: " + soma);
                Console.ReadLine();
            }
        }
    }
}
