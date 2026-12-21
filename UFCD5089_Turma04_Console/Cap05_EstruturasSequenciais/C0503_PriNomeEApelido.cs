//***************************************************
//Capítulo 05 - Estruturas Sequenciais
//*****************************************************
//Problema:

//Enunciado:

//Faça um programa que receve o primeiro nome e o apelido de uma pessoa e apresenta o nome completo.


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
//         prinome   -->   |    ?     |  
//         apelido   -->   |    ?     |  -> nomeCompleto
//                         | Programa |
//                         |          |
//                         +----------+

//  1.2 Como classificar os dados do programa?

//     prinome  -> dado não literal, variável alfanumérica, cadeia de caracteres (string).
//     apelido  ->  dado não literal, variável alfanumérica, cadeia de caracteres (string).
//     nomeCompleto -> dado não literal, variável alfanumérica, cadeia de caracteres (string).

//2. Algoritmo

//     02.01  Obter entradas

//       02.1 Obter o valor do primeiro nome a partir do tecladoe atribuir o valor captado à variável "prinome".
//       02.2 Obter o valor do apelido a partir do teclado e atribuir o valor captado à variável "apelido".

//      02.2Processar as entradas
//      Juntar ou concatenar o valor das variáveis "prinome" e "apelido" e atribuir o resultado à variável "nomeCompleto".
//       
//          

//     02.3 Apresentar o resultado
//      Apresentar o valor da variável "nomeCompleto" no monitor do computador.

//***********************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap05_EstruturasSequenciais
{
    internal class C0503_PriNomeEApelido
    {
        // Função principal do programa.
        public static void MainC0503(string[] args)
        {
            // 01. Dados
            // 01.01 Declaração e inicialização de variáveis.
            string priNome = "", apelido = "", nomeCompleto = "";


            // 02. Algoritmo
            // 02.1 Obter entradas
            Console.Write("Digite o primeiro nome: ");
            priNome = Console.ReadLine();
            Console.Write("Digite o apelido: ");
            apelido = Console.ReadLine();

            // 02.2 Processar entradas
            //  "+" - operador de junção ou concatenação de cadeias de caracteres (strings).
            nomeCompleto = priNome + " " + apelido;

            // 02.3 Apresentar saída
            Console.WriteLine("O nome completo é: " + nomeCompleto + ".");
            // Ou
            //Console.WriteLine("O nome completo é: " + priNome + " " + apelido + ".");

        } // Fim da função MainC0503
    } // Fim da classe C0503_PriNomeEApelido
} // Fim do namespace UFCD5089_Turma04_Console.Cap05_EstruturasSequenciais