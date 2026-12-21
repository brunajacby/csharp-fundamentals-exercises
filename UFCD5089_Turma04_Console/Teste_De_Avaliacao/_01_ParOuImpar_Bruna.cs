using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao
{
    internal class _01_ParOuImpar_Bruna
    {
        // Função principal do programa
        static void Maint01(string[] args)
        {
            Console.WriteLine("Digite um número entre 3 e 20:");
            int numero = Convert.ToInt32(Console.ReadLine());

            // verificar se o número está entre 3 e 20
            if (numero >= 3 && numero <= 20)
            {
                // se o resto da divisao por 2 for 0 é par
                if (numero % 2 == 0)
                {
                    Console.WriteLine("O número é par.");
                }
                else
                {
                    Console.WriteLine("O número é ímpar.");
                }
            }
            // se o número não estiver entre 3 e 20, exibir mensagem de erro
            else
            {
                Console.WriteLine("Número inválido.");
            }

            Console.ReadLine();
        } // Fim da função Main ().
    } //Fim da classe _01_ParOuImpar_Bruna.
} // Fim do namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao.