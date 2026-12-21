// Capítulo 6 - Exercício 03 - Validação de dados
//
//*********************************************************************************
//
// Enunciado: elabore um programa que
// recebe a nota final de uma avaliação de
// uma UC/UFCD e apresenta a mensagem
// de "Validado!  ou "Não validado!".
//
//  Versão 2.0 - Melhorias:
//  - Considere os casos de nota inválida!
//  
//  Especificações: enunciado do problema.
//  Robustez do programa: coniderar os casos de nota inválida.
//
//  Casos a considerar:
//  - NotaFinal < 0,0 -> mensagem = "Nota inválidada! Número negativo!"
//  - NotaFinal > 20,0 -> mensagem = "Nota inválidada! Número acima de 20!"
// *********************************************************************************
//
//  Versão 3.0 Melhorias na performace
//
//  Colocar em primeiro lugar - primeiro teste,
//  o caso mais comum: "Validado!".
//  
//  De seguinda "Não validado!"
//
//  "Nota inválidada! Número acima de 20!"
//
//  "Nota inválidada! Número negativo!"
//
//****************************************************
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
//                         |          |     +2 casos de nota inválidada!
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
//          Considerar os casos de nota inválida.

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
    internal class C060103_ValidaOuNaoV3_Bruna
    {
        // Função principal do programa.
        public static void MainC0603(string[] args)
        {
            // Declaração de variáveis
            float notaFinal = 0;
            string mensagem = "";

            // Algoritmo
            // Obter entradas
            Console.Write("Digite a nota final da UC/UFCD: ");
            notaFinal = Convert.ToSingle(Console.ReadLine());

            // Processar as entradas
            if (notaFinal >= 9.5 && notaFinal <= 20)
            {
                mensagem = "Validado!";
            }// >= 0 e < 9.5
            if (notaFinal <0.0)
            {
                mensagem = "Nota inválidada! Número negativo!";
            } // >= 0.0
            else if (notaFinal <9.5)
            {
                mensagem = "Não validado!";

            }// >= 9.5
            else if (notaFinal <= 20)
            {
                mensagem = "Validado!";
            }//> 20
            else
            {
                mensagem = "Nota inválidada! Número acima de 20!";
            }


            // Apresentar o resultado
            Console.WriteLine(mensagem);
        }
    }// Fim da classe C060101_ValidaOuNao_Bruna
}//Fim do namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao
