using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercioCasa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("     SISTEMA DE APROVAÇÃO");
            Console.WriteLine("=================================");

            Console.Write("Digite o nome do aluno: ");
            string nome = Console.ReadLine();

            Console.Write("Digite a primeira nota: ");
            double nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a segunda nota: ");
            double nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a terceira nota: ");
            double nota3 = Convert.ToDouble(Console.ReadLine());

            double media = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine();
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Aluno: " + nome);
            Console.WriteLine("Média: " + media.ToString("F2"));


            if (media >= 6)
            {
                Console.WriteLine("Situação: APROVADO!");
            }
            else if (media >= 4)
            {
                Console.WriteLine("Situação: RECUPERAÇÃO.");
            }
            else
            {
                Console.WriteLine("Situação: REPROVADO.");
            }

        }
    }
}
