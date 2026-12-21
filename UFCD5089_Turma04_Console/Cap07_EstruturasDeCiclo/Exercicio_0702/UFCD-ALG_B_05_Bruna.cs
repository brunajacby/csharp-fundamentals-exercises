//**********************************************************************************
// Estudo da instrução de ciclo ou repetição: while.
//**********************************************************************************
// Conteúdos: instrução de ciclo/repetição/iteração: while.
//**********************************************************************************
// Enunciado: Apresenta os números de 5 a 20 de 1 em 1.
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo
{
    internal class UFCD_ALG_B_05_Bruna
    {
        // Função principal do programa.
        static void MainEx070204(string[] args)
        {
            // 01. Dados
            int conta = 0;              // Variável contadora do ciclo.

            // 02. Algoritmo
            Console.Clear();            // Limpa o ecrã da consola.
            Console.WriteLine("1.Apresenta os numeros de 5 a 20 de 1 em 1:\n");

            conta = 5;                  // Valor inicial da variável contadora.

            // Ciclo "while": repete enquanto "conta" for menor ou igual a 20.
            while (conta <= 20)
            {
                Console.WriteLine("Numero: " + conta + ".\n");
                conta++;                // Variação: aumenta 1 a cada volta.
            }

            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();             // -> espera uma letra

        } // Fim da função "Main()".
    } // Fim da classe "C0714_Ex14ContaDe5a20de1em1While_Bruna".
} // Fim do "namespace".
