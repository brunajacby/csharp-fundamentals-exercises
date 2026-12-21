//***********************************************************************************************
//  Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou"Arrays")
//***********************************************************************************************
//  Enunciado do problema:
//
//      Faça um programa em C# que apresenta a média de 5 números.
//      
//      Versão 1.0 - Vetor ou "array" de 5 elementos do tipo double.
//
//      Versão 2.0 - Utilizar uma constante para o número de elementos do vetor.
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
//      Entradas : 5 números do tipo double.
//                 - Veto de 5 elementos do tipo double.
//      Saídas: Média dos 5 números do tipo double.
//
// 01.02 Como classificar os dados do programa?
//
//      numeros - dado vetorial não-literal, variável,
//               numérico do tipo decimal (double).   
//      media  - dado escalar não-literal, variável,
//               numérico do tipo decimal (double). 
//
//***************************************************************************************************
// 02 Algoritmo:
//
//          02.01 Obter entradas
//                Obter cada um dos cinco valores a partir do teclado e 
//                armazenar cada um deles numa posição do vetor números.
//
//          02.02 Processamento dessas entradas
//                Calcular a média dos cinco valores armazenados no vetor números .
//
//          02.03 Apresentar a saída
//                Apresentar a média calculada na etapa anterior, na consola ou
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
    internal class C080102_MediaDe5V2_Bruna
    {
        //Função principal do programa.
        public static void MainC0802(string[] args)
        {
            // 01. Dados
            // 01.01 Definição de uma constante.
            const int NUMVALORES = 7; 

            // 01.02 Entradas
            double[] numeros = new double[NUMVALORES]; //Vetor de 5 elementos do tipo double.
            
            // 01.03 Saída
            double media = 0.0; // Variável do tipo "double"
                                // para armazenar a média dos 5 números.

            // 02. Algoritmo
            // 02.01 Obter entradas
            for (int contaGaveta = 0; contaGaveta < NUMVALORES; contaGaveta++)
            {
                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                numeros[contaGaveta] = Convert.ToDouble(Console.ReadLine());
            }

            // 02.02 Processamento dessas entradas
            double soma = 0.0; 

            for (int contaGaveta = 0; contaGaveta < NUMVALORES; contaGaveta++)
            {
                soma = soma + numeros[contaGaveta];
            }

            media = soma / NUMVALORES;

            // 02.03 Apresentar a saída
            Console.WriteLine($"Média: {media}");

        } // Fim da função "Main()".

    } // Fim da classe "C080102_MediaDe5V2_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos".