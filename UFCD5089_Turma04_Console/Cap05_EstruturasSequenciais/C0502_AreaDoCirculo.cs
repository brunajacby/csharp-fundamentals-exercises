//***************************************************
//Capítulo 05 - Estruturas Sequenciais
//*****************************************************
//Problema:

//Enunciado:

//Faça um programa que calcula a área do círculo.
//AreaCirc = PI x raio x raio   (ou PI x raio²)

//****************************************************
//Solução:
//******************************************************
//    1. Dados:
//  1.1 Quais são os dados do programa?
//  1.2 Como classificar os dados do programa?

//  1.1 Quais são os dados do programa?
//   Análise de entradas-saídas

//                         +----------+
//                         |          |
//         raio      -->   |    ?     |  -> areaCirc
//                         | Programa |
//                         |          |
//                         +----------+

//  1.2 Como classificar os dados do programa?

//     PI       -> dado literal, constante, numérica decimal (float).
//     raio     -> dado não literal, variável, numérica decimal (float).
//     areaCirc -> dado não literal, variável, numérica decimal (float).

//2. Algoritmo

//      Obter entradas

//       -> Obter o valor do raio a partir do teclado.

//      Processar as entradas

//       -> Multiplicar PI pelo valor da variável "raio" ao quadrado
//          e atribuir o resultado à variável "areaCirc".

//     Apresentar o resultado

//      -> Arredondar "areaCirc" a 2 casas decimais.
//      -> Apresentar o valor da variável "areaCirc" no monitor do computador.


//***********************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap05_EstruturasSequenciais
{
    internal class C0502_AreaDoCirculo
    {
        // Função principal do programa.
        public static void MainC0502(string[] args)
        {
            // 01. Dados
            // Declaração de constantes e variáveis.
            const float PI = 3.14159f;
            // Ou
            // const float PI = (float)Math.PI;
            float raio = 0.0f;
            float areaCirc = 0.0f;

            // 02. Algoritmo.
            // 02.1 Obter entradas.
            Console.Write("Digite o valor do raio do círculo (cm): ");
            raio = float.Parse(Console.ReadLine());

            // 02.2 Processar entradas.
            // areaCirc = PI * raio * raio;
            // Ou
            areaCirc = PI * (float)Math.Pow(raio, 2);
            // Ou (usando o PI da biblioteca, que é double)
            // areaCirc = (float)(Math.PI * Math.Pow(raio, 2));

            // 02.3 Apresentar saída.
            // Arredondar o resultado a 2 casas decimais.
            areaCirc = (float)Math.Round(areaCirc, 2);

            Console.WriteLine("A área do círculo é: " +
            areaCirc.ToString("F2") + " cm2.");

            // Ou
            Console.WriteLine("A área do círculo é: {0:F2} cm2.", areaCirc);

            // Ou
            Console.WriteLine("A área do círculo é: " +
            string.Format("{0:0.00}", areaCirc) + " cm2.");

        } // Fim da função Main
    } // Fim da classe C0502_AreaDoCirculo
} // Fim do namespace UFCD5089_Turma04_Console.Cap05_EstruturasSequenciais