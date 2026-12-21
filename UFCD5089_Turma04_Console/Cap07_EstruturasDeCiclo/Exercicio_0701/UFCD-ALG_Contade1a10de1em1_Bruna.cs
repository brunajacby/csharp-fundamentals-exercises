//**********************************************************************************
// Estudo da instrução de ciclo ou repetição: for.
//**********************************************************************************
// Conteúdos: instrução de ciclo/repetição/iteração: for.
//**********************************************************************************
// Enunciado: Apresenta os números de 1 a 10 de 1 em 1.
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo.Exercicio_0701
{
    internal class UFCD_ALG_Contade1a10de1em1_Bruna
    {
        // Função principal do programa.
        static void MainEx070102(string[] args)
        {
            // 01. Dados
            int conta = 0;

            // 02. Algoritmo
            Console.Clear();
            Console.WriteLine("1.Apresenta os números de 1 a 10 de 1 em 1:\n");

            for (conta = 1; conta < 11; conta++)
                Console.WriteLine("Numero: " + conta + ".\n");

            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();     // -> espera uma letra

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".
