//****************************************************************************************************************
// Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou "Arrays")
//****************************************************************************************************************
// Enunciado do problema:
//
//      Faça um programa em C# wue apresenta de forma descendente
//      um conjunto de valores indicados pelo utilizador.
//****************************************************************************************************************
//Solução:
// 01. Dados:
//      01.01 Quais são os dados do programa?
//      01.02 Como classificar os dados do programa?
//
// 01.01 Quais são os dados do programa?
//      Análise de Entradas/Saídas
//
//      Entrada1: número de valores a receber.
//      Entrada2: n valores recebidos do teclado -
//                - vetor com n elementos - "NumerosIN".
//      Saída: n valores ordenados de forma descendente -
//             - vetor com n elementos - "NumerosOUT".
//
// 01.02 Como classificar os dados do programa?
//
//      NumValores - dado não-literal escalar, variável,
//                   numérico inteiro (int).
//      NumerosIN  - dado não-literal vetorial, variável, numérico decimal (double).
//      NumerosOUT - dado não-literal vetorial, variável, numérico decimal (double).
//****************************************************************************************************************
// 02. Algoritmo
//
//      02.01 Obter entradas
//            Obter a partir do teclado o número de valores que vão ser
//            ordenados e guardar esse valor na variável "NumValores".
//            Obter os valores a ordenar a partir do teclado e guarda-los
//            no vetor "numerosIN".
//
//      02.02 Processamento das entradas
//            Transportar os valores do vetor "numerosIN" para o vetor
//            "numerosOUT". Ordenar de forma descendente os valores do vetor
//            "numerosOUT".
//
//      02.03 Apresentação da saída
//            Apresentar os valores ordenados do vetor "numerosOUT".
//****************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos
{
    internal class C080107_OrdemDescendenteDeNValores_Bruna
    {
        public static void MainC0807(string[] args)
        {
            // 01. Dados
            // 01.01 Entradas
            //       Obtenção do número de valores a receber
            Console.Write("Quantos valores quer inserir? ");
            int NumValores = Convert.ToUInt16(Console.ReadLine());

            double[] numerosIN = new double[NumValores];

            // 01.02 Saída.
            double[] numerosOUT = new double[NumValores];

            // 02. Algoritmo
            // 02.00 Inicialização dos vetores.
            for (int contaGaveta = 0; contaGaveta < NumValores; contaGaveta++)
            {
                numerosIN[contaGaveta] = 0;
                numerosOUT[contaGaveta] = 0;
            }

            // 02.01 Obter as entradas
            for (int contaGaveta = 0; contaGaveta < NumValores; contaGaveta++)
            {
                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                numerosIN[contaGaveta] = Convert.ToDouble(Console.ReadLine());
                numerosOUT[contaGaveta] = numerosIN[contaGaveta];
            }


            // 02.02 Processamento das entradas.
            bool HouveTroca = false;


            do
            {
                HouveTroca = false;

                for (int contaGaveta = 0; contaGaveta < (NumValores - 1); contaGaveta++)
                {
                    if (numerosOUT[contaGaveta] < numerosOUT[contaGaveta + 1])
                    {
                        // Trocar os números.
                        double CaixaVazia = numerosOUT[contaGaveta + 1];
                        numerosOUT[contaGaveta + 1] = numerosOUT[contaGaveta];
                        numerosOUT[contaGaveta] = CaixaVazia;

                        HouveTroca = true;
                    }

                } // Fim do ciclo "for".
            } while (HouveTroca);


            // 02.03 Apresentação da saída.
            Console.Write("Valores Originais:");
            for (int contaGaveta = 0; contaGaveta < NumValores; contaGaveta++)
            {
                Console.Write($" {numerosIN[contaGaveta]}");

            }
            Console.WriteLine();

            Console.Write("Valores Ordenados:");
            for (int contaGaveta = 0; contaGaveta < NumValores; contaGaveta++)
            {
                Console.Write($" {numerosOUT[contaGaveta]}");

            }
            Console.WriteLine();


        } // Fim da função "Main()".

    } // Fim da classe
} // Fim do namespace


