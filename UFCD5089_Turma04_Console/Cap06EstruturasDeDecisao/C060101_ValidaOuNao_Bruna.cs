// Capítulo 6 - Exercício 01 - Validação de dados
//
//************************************************************
//
// Enunciado: elabore um programa que
// recebe a nota final de uma avaliação de
// uma UC/UFCD e apresenta a mensagem
// de "Validado!  ou "Não validado!".
//
////****************************************************
//Solução:
//******************************************************
//    1. Dados:
//  1.1 Quais são os dados do programa?
//  1.2 Como classificar os dados do programa?

//  1.1 Quais são os dados do programa?
//   Análise de entradas-saidas

//                         +----------+
//   notaFinal   --->      |          |  -> mensagem
//                         |      ?   |
//                         | Programa |  "Validado!" ou "Não validado!"
//                         |          |
//                         +----------+

//     notaFinal -> dado não literal, variável númerica, número real (float).
//     mensagem  -> dado não literal, variável alfanumérica, cadeia de caracteres (string).
//     areaRect -> dado não literal, variável, númerica deciaml (float).

//      2. Algoritmo

//      Obter entradas

//       -> Obter o valor da nota final obtida UC/UFCD a partir
//       do teclado e atribuir a variável "notaFinal".


//      Processar as entradas

//       -> Se o valor da variável "notaFinal" for maior ou igual a 9,5
//          então atribuir a variável "mensagem" o valor "Validado!
//          " caso contrário atribuir a variável "mensagem" o valor "Não validado!".

//     Apresentar o resultado

//      -> Apresentar o valor da variável "mensagem" no monitor do computador.


//***********************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao
{
    internal class C060101_ValidaOuNao_Bruna
    {
        // Função principal do programa.
        public static void MainC0601(string[] args)
        {
            // Declaração de variáveis
            float notaFinal = 0;
            string mensagem = "";

            // Algoritmo
            // Obter entradas
            Console.Write("Digite a nota final da UC/UFCD: ");
            notaFinal = Convert.ToSingle(Console.ReadLine());

            // Processar as entradas
            if (notaFinal >= 9.5f)
            {
                mensagem = "Validado!";
            }
            else
            {
                mensagem = "Não validado!";
            }

            // Apresentar o resultado
            Console.WriteLine(mensagem);
        }
    }// Fim da classe C060101_ValidaOuNao_Bruna
}//Fim do namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao
