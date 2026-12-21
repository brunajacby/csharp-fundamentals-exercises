// Capítulo 6 - Exercício 04 - Validação de dados
//
//*********************************************************************************
//
// Enunciado: elabore um programa que
// recebe a nota final de um fim de 
// periodo (valor inteiro) e apresente
// a mensagem de: 
// Se a nota final for igual a 1,
// apresentar a mensagem "mau!"

// Se a nota final for igual a 2,
// apresentar a mensagem "insuficiente!"
//
// Se a nota final for igual a 3,
// apresentar a mensagem "Satisfaz!"
// 
// Se a nota final for igual a 4,
// apresentar a mensagem "Bom"
//
// Se a nota final for igual a 5,
// apresentar a mensagem "Excelente"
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
//                         | Programa |  -> 5 casos especificados.
//                         |          |         +
//                         |          |  1 caso de nota inválida!  
//                         +----------+

//     notaFinal -> dado não literal, variável númerica, número real (int).
//     mensagem  -> dado não literal, variável alfanumérica, cadeia de caracteres (string).
//     areaRect -> dado não literal, variável, númerica deciaml (float).

//      2. Algoritmo

//      Obter entradas
//
//      Seis casos a considerar:

//      Processar as entradas
//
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
    internal class C060104_Classifica_Bruna
    {
        // Função principal do programa.
        public static void MainC0604(string[] args)
        {
            // Declaração de variáveis
            int notaFinal = 0; // Variável númerica, número inteiro (int).
            string mensagem = ""; // Variável alfanúmerica, cadeia de caracteres (string)

            // Algoritmo
            // Obter entradas
            Console.Write("Digite a nota final obtida a disciplina (1-5): ");
            notaFinal = Convert.ToInt32(Console.ReadLine());

            // Processar as entradas
            if (notaFinal == 1)
            {
                mensagem = "Mau!";
            }
            else if (notaFinal == 2)
            {
                mensagem = "Insuficiente!";
            }
            else if (notaFinal == 3)
            {
                mensagem = "Satisfaz!";
            }
            else if (notaFinal == 4)
            {
                mensagem = "Bom!";
            }
            else if (notaFinal == 5)
            {
                mensagem = "Excelente!";
            }
            else
            {
                mensagem = "Nota inválida! Digite um valor entre 1 e 5.";
            }

            // Apresentar o resultado
            Console.WriteLine(mensagem);
            Console.ReadLine();

        } // Fim da função "Main()".
    } // Fim da classe C0604_ValidacaoDeDados_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao
