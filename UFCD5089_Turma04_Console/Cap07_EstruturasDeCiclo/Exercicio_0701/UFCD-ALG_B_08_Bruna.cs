//**********************************************************************************
// Estudo da instrução de ciclo ou repetição: for.
//**********************************************************************************
// Conteúdos: instrução de ciclo/repetição/iteração: for.
//**********************************************************************************
// Enunciado: Apresenta os números de 5 a 20 de 3 em 3.
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo.Exercicio_0701
{
    internal class UFCD_ALG_B_08_Bruna
    {
        // Função principal do programa.
        static void MainEx070106(string[] args)
        {
            // 01. Dados
            int conta = 0;              // Variável contadora do ciclo.

            // 02. Algoritmo
            Console.Clear();            // Limpa o ecrã da consola.
            Console.WriteLine("1.Apresenta os números de 5 a 20 de 3 em 3:\n");

            // Ciclo "for": começa em 5, repete enquanto "conta" for menor que 21
            // e aumenta 3 a cada volta.
            for (conta = 5; conta < 21; conta += 3)     // "+=" - operador aritmético de atribuição.
                Console.WriteLine("Numero: " + conta + ".\n");

            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();             // -> espera uma letra

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".
