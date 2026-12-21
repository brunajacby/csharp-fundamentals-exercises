//***********************************************************************************************
//  Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou"Arrays")
//***********************************************************************************************
//  Enunciado do problema:
//
//      Faça um programa em C# que apresenta o menor de um conjunto de valores
//      inseridos pelo utilizador.
//
//************************************************************************************************
// Solução:
// 01. Dados:
//      01.01 Quais são os dados do programa?
//      01.02 Como classificar os dados do programa?
//
// 01.01 Quais são os dados do programa?
// 01.02 Análise dos dados do programa
//
//      Entradas : n números do tipo double.
//                 - Vetor de n elementos do tipo double.
//      Saídas: Mínimo dos n números do tipo double.
//
// 01.02 Como classificar os dados do programa?
//
//      numeros - dado vetorial não-literal, variável,
//               numérico do tipo decimal (double).   
//      mínimo  - dado escalar não-literal, variável,
//               numérico do tipo decimal (double). 
//
//***************************************************************************************************
// 02 Algoritmo:
//
//          02.01 Obter entradas
//                Obter cada um dos n valores a partir do teclado e 
//                armazenar cada um deles numa posição do vetor números.
//
//          02.02 Processamento dessas entradas
//                Obter o menor dos n valores armazenados no vetor números .
//
//          02.03 Apresentar a saída
//                Apresentar o menor dos valores na consola ou
//                terminal.
//
//*****************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos
{
    internal class C080105_MinimoDeN_Bruna
    {
        // Função principal do programa
        public static void MainC0805(string[] args)
        {
            // 01. Dados
            // 01.01 Obter o número de valores a inserir.
            Console.Write("Quantos valores quer inserir? ");
            int NumValores = Convert.ToInt32(Console.ReadLine());

            // 01.02 Entradas
            double[] numeros = new double[NumValores];

            // 01.03 Saída
            double minimo  = 0.0;

            // 02. Algoritmo
            // 02.01 Obter entradas
            for (int contaGaveta = 0; contaGaveta < NumValores; contaGaveta++)
            {
                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                numeros[contaGaveta] = Convert.ToDouble(Console.ReadLine());
            }

            // 02.02 Processar as entradas.
            minimo = numeros[0];

            for (int contaGaveta = 1; contaGaveta < NumValores; contaGaveta++)
            {
                if (numeros[contaGaveta] < minimo)
                    minimo = numeros[contaGaveta];
            }

            // 02.03 Apresentar a saída.
            Console.WriteLine($"Mínimo: {minimo:F2}.");

        } // Fim do Main
    } // Fim da classe
} // Fim do namespace