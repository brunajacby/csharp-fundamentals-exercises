//**********************************************************************************
// Capítulo 6 - Exercício 03 - Maior de Dois, porventura iguais (versão com operador condicional)
//**********************************************************************************
// Enunciado: elabore um programa que imprima o maior
// de dois números quaisquer.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler os dois números.
//      2. Determinar o maior, comparando os dois números:
//          2.1 Imprimir o maior se um número for maior do
//              que o outro.
//          2.2 Imprimir uma mensagem se os dois números forem iguais.
//**********************************************************************************
// Pseudo-código:
// Ler(A, B)
// Se A > B
//      Então Escrever(A, " é o maior.")
//      Senão
//          Se A < B
//              Então Escrever(B, " é o maior.")
//              Senão Escrever("Os números são iguais!")
//          FimSe
// FimSe
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios_0603
{
    internal class UFCD_ALG_MaiorDeDoisII_Bruna
    {
        // Função principal do programa.
        static void MainEx060303(string[] args)
        {
            // 01. Dados
            Console.Write("Digite um número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite um número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            // 02. Algoritmo
            // Operador condicional encadeado:
            //      1.º testa se são iguais;
            //      2.º se não forem, testa qual é o maior.
            string Msg = (A == B) ? "Os dois números são iguais!" :
                         (A > B) ? A + " é o maior." : B + " é o maior.";

            // 03. Resultado
            Console.WriteLine(Msg);
            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".