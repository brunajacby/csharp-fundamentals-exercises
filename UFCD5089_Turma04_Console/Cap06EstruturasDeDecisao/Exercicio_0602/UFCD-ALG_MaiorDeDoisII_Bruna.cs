//**********************************************************************************
// Capítulo 6 - Exercício 03 - Maior de Dois, porventura iguais (versão com "switch")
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

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicio_0602
{
    internal class UFCD_ALG_MaiorDeDoisII_Bruna
    {
        // Função principal do programa.
        static void MainEx060203(string[] args)
        {
            // 01. Dados
            Console.Write("Digite um número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite um número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            // 02. Algoritmo
            // Primeiro "switch": se a diferença for 0, os números são iguais.
            switch (A - B)
            {
                case 0:
                    Console.WriteLine("Os dois números são iguais!");
                    break;
                default:
                    {
                        // Segundo "switch" (encadeado): decide qual é o maior.
                        switch (A > B)
                        {
                            case true:
                                Console.WriteLine("{0} é o maior", A);
                                break;
                            default:
                                Console.WriteLine("{0} é o maior", B);
                                break;
                        } // Fim do "switch" interno.
                        break;
                    }
            } // Fim do "switch" externo.

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".