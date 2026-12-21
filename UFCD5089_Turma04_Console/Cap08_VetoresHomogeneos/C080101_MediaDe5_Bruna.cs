//***********************************************************************************************
//  Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou"Arrays")
//***********************************************************************************************
//  Enunciado do problema:
//
//      Faça um programa em C# que apresenta a média de 5 números.
//      
//      Versão 1.0 - Vetor ou "array" de 5 elementos do tipo double.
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
    internal class C080101_MediaDe5_Bruna
    {
        //Função principal do programa.
        public static void MainC0801(string[] args)
        {
            // 01. Dados
            // 01.01 Entradas
            double[] numeros = new double[5]; // Vetor de 5 elementos do tipo "double".
            // "double[]" - vetor de "doubles". "[]" - "vetor de".
            // "numeros" - identificador do vetor de 5 elementos do tipo "double".
            // "new" - operador de criação de instâncias de tipos.
            //       - operador que obtém a memória necessária para armazenar
            //         os 5 elementos do tipo "double".
            // "double[5]" - tipo do vetor e número de elementos a criar.

            // 01.02 Saída
            double media = 0.0; // Variável do tipo "double"
                                // para armazenar a média dos 5 números.

            // 02. Algoritmo
            // 02.01 Obter entradas
            for (int contaGaveta = 0; contaGaveta < 5; contaGaveta++)
            {
                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                numeros[contaGaveta] = Convert.ToDouble(Console.ReadLine());
            }

            // Versão sem ciclo (substituída pelo "for" acima):
            //
            // Console.WriteLine("Insira o valor 1: ");
            // numeros[0] = Convert.ToDouble(Console.ReadLine());
            //
            // Console.WriteLine("Insira o valor 2: ");
            // numeros[1] = Convert.ToDouble(Console.ReadLine());
            //
            // Console.WriteLine("Insira o valor 3: ");
            // numeros[2] = Convert.ToDouble(Console.ReadLine());
            //
            // Console.WriteLine("Insira o valor 4: ");
            // numeros[3] = Convert.ToDouble(Console.ReadLine());
            //
            // Console.WriteLine("Insira o valor 5: ");
            // numeros[4] = Convert.ToDouble(Console.ReadLine());

            // 02.02 Processamento dessas entradas
            double soma = 0.0; // Variável para acumular a soma dos 5 números.

            // 1.ª forma de calcular a soma dos 5 números armazenados no vetor "numeros".
            // soma = numeros[0] + numeros[1] + numeros[2] + numeros[3] + numeros[4];

            // 2.ª forma de calcular a soma dos 5 números armazenados no vetor "numeros".
            /*
            soma = soma + numeros[0];
            soma = soma + numeros[1];
            soma = soma + numeros[2];
            soma = soma + numeros[3];
            soma = soma + numeros[4];
            */

            // 3.ª forma de calcular a soma dos 5 números armazenados no vetor "numeros".
            for (int contaGaveta = 0; contaGaveta < 5; contaGaveta++)
            {
                soma = soma + numeros[contaGaveta];
            }

            media = soma / 5.0;

            // 02.03 Apresentar a saída
            Console.WriteLine($"Média: {media}");

        } // Fim da função "Main()".

    } // Fim da classe "C080101_MediaDe5_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos".