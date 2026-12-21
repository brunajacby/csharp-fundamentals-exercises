//***************************************************
//Capítulo 05 - Estruturas Sequenciais
//*****************************************************
//Problema:

//Enunciado:

//Faça um programa que calcula a área do retângulo.
//AreaRect = largura x altura

//****************************************************
//Solução:
//******************************************************
//    1. Dados:
//  1.1 Quais são os dados do programa?
//  1.2 Como classificar os dados do programa?

//  1.1 Quais são os dados do programa?
//   Análise de entradas-saidas

//                         +----------+
//         largura   -->   |          |  -> areaRect
//         altura   -->   |      ?   |
//                         | Programa |
//                         |          |
//                         +----------+

//     largura -> dado não literal, variável, númerica deciaml (float).
//     altura -> dado não literal, variável, númerica deciaml (float).
//     areaRect -> dado não literal, variável, númerica deciaml (float).

//2. Algoritmo

//      Obter entradas

//       -> Obter o valor da largura a partir do teclado.
//       -> Obter o valor da altura a partir do teclado.

//      Processar as entradas

//       -> multiplicar os valores das variáveis "lagura" e "altura" e atribuir o resultado á váriável "AreaRect".

//     Apresentar o resultado

//      -> Apresentar o valor da variável "areaRect" no monitor do computador.


//***********************************************************************************************************************
using UFCD5089_Turma04_Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap05_EstruturasSequenciais
{
    internal class C0501_AreaDoRetangulo
    {
        // Função principal do programa.
        public static void MainC0501(string[] args)
        {
            // 01. Dados
            float largura = 0;
            float altura = 0;
            float areaRect = 0;

            // 02. Algoritmo.
            // 02.1 Obter entradas.
            Console.Write("Digite a largura do retângulo: ");
            largura = (float)Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a altura do retângulo: ");
            altura = (float)Convert.ToDouble(Console.ReadLine());

            // 02.2 Processar entradas.
            areaRect = largura * altura;

            // 02.3 Apresentar saída.
            Console.WriteLine("Área do retângulo: " +
            areaRect.ToString("F2") + " cm2.");

            // Ou
            Console.WriteLine("Área do retângulo: {0:F2} cm2.", areaRect);

            // Ou
            Console.WriteLine("Área do retângulo: " +
            string.Format("{0:0.00}",areaRect)+ " cm2.");

        }
    }
}





























































































































































































































































































































































































































