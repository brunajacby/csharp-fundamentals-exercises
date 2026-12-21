//**********************************************************************************
// Capítulo 6 - Exercício 01 - Maior de Dois (versão com "switch")
//**********************************************************************************
// Enunciado: elabore um programa que imprima
// o maior de dois números diferentes.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler os dois números.
//      2. Determinar o maior, comparando os dois números.
//      3. Imprimir o maior.
//**********************************************************************************
// Pseudo-código:
// Ler(A, B)
// Se A > B
//      Então Maior := A
//      Senão Maior := B
// FimSe
// Escrever(Maior, " é o maior dos dois números
//      que digitou: ", A, " e ", B)
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicio_0602
{
    internal class UFCD_ALG_MaiorDeDois_Bruna
    {
        // Função principal do programa.
        static void MainEx060201(string[] args)
        {
            // 01. Dados
            // 1. Apresenta a mensagem para inserir o valor de A.
            Console.Write("Digite um número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            // 2. Apresenta a mensagem para inserir o valor de B.
            Console.Write("Digite um número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            // 02. Algoritmo
            // 3. Decide qual o maior.
            double Maior = 0;
            switch (A > B)                  // Instrução de seleção "switch".
            {
                case true:                  // Se A > B for verdadeiro.
                    Maior = A; break;
                default:                    // Em qualquer outro caso.
                    Maior = B; break;
            } // Fim do "switch".

            // 03. Resultado
            // 4. Apresenta o maior de dois números.
            Console.WriteLine("{0} é o maior dos dois números: {1} e {2}", Maior, A, B);

            Console.ReadLine();             // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".