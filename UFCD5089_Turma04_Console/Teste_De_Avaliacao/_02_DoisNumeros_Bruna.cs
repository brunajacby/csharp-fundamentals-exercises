using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao
{
    internal class _02_DoisNumeros_Bruna
    {
        static void Maint02(string[] args)
        {
            // 01. Dados
            Console.Write("Digite um número entre 1 e 50:");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite um número entre 1 e 50:");
            double B = Convert.ToDouble(Console.ReadLine());

            double Resultado = 0;

            // 02. Algoritmo
            // 02.01 Validar se os dois números estão entre 1 e 50
            if (A >= 1 && A <= 50 && B >= 1 && B <= 50)
            {
                // 02.02 Se os dois forem menores que 20, faz a subtração
                if (A < 20 && B < 20)
                    Resultado = A - B;
                // 02.03 Se os dois forem maiores que 40, faz a divisão
                else if (A > 40 && B > 40)
                    Resultado = A / B;
                // 02.04 Nos outros casos, faz a multiplicação
                else
                    Resultado = A * B;

                // 03. Resultado
                Console.WriteLine("O resultado é {0}", Resultado);
            }
            // 02.05 Se algum número estiver fora do intervalo, avisa
            else
                Console.WriteLine("Os números têm de estar entre 1 e 50.");

            Console.ReadLine();
        } // Fim da Main ().
    } // Fim da classe _02_DoisNumeros_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao