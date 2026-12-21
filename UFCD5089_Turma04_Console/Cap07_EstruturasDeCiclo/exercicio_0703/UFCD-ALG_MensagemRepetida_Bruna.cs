//**********************************************************************************
// Capítulo 7 - Exercício 01 - Mensagem Repetida
//**********************************************************************************
// Estruturas de Ciclo ou de Repetição do C#
//
// Para que servem?
//      Permitem executar um conjunto de instruções várias vezes sem haver
//      necessidade de as escrever mais do que uma vez.
//
// Como é constituída uma estrutura repetitiva?
// Uma estrutura repetitiva é constituída por:
//      - Uma instrução de controlo de ciclo: controla quantas vezes o ciclo
//        vai ser repetido.
//
//      - O corpo do ciclo: conjunto de instruções que será repetido sempre que
//        a instrução de controlo de ciclo o permitir.
//
// Instruções de Controlo de Ciclo
// Ciclos de contagem: número de repetições controlada por uma variável
// contadora:
//      - for
//      - foreach
//
// Ciclos Condicionais: número de repetições controlada por uma condição:
//      - while
//      - do-while
//**********************************************************************************
// Instrução Repetitiva - Ciclo "do-while"
//
// VInicial
// do {
//      ...
//      variação do valor final
// } while(Condição de manutenção do ciclo);
//
//**********************************************************************************
// Enunciado: elabore um programa que imprima dez vezes a mensagem
// "Bem-vindo ao C#!".
//**********************************************************************************
// Top-Down Approach:
//
//      1. Repetir dez vezes
//          1.1 Escrever a mensagem.
//
//**********************************************************************************
// Constantes
//
// Constante    - Tipo          - Valor             - Significado
// Mensagem       Alfanumérico    "Bem-vindo ao C#!"  Mensagem a imprimir.
//
//**********************************************************************************
// Pseudo-código:
//
// Mensagem := "Bem-vindo ao C#!"
// I := 1
// Fazer
//      Escrever(Mensagem)
//      I := I + 1
// Enquanto I <= 10
//
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo.exercicio_0703
{
    internal class UFCD_ALG_MensagemRepetida_Bruna
    {
        // Função principal do programa.
        static void MainEx070301(string[] args)
        {
            // 01. Dados
            const string Mensagem = "Bem-vindo ao C#!";

            int I = 1;                  // Valor inicial da variável contadora.

            // 02. Algoritmo
            // Ciclo "do-while": executa primeiro e só depois testa a condição.
            do
            {
                Console.WriteLine(Mensagem);
                I++;                    // Variação: aumenta 1 a cada volta.
            } while (I <= 10);          // Atenção: leva ";" no fim.

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();             // -> espera uma letra

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".