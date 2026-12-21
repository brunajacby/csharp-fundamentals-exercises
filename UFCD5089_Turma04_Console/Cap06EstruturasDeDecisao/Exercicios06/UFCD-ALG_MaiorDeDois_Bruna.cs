//**********************************************************************************
// Capítulo 6 - Exercício 01 - Maior de Dois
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

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06
{
    internal class UFCD_ALG_MaiorDeDois_Bruna
    {
        // Função principal do programa.
        static void MainEx060101(string[] args)
        {
            // 01. Dados
            Console.Write("Digite um número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite um número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            double Maior = 0;

            // 02. Algoritmo
            // Instrução condicional "if-else": compara os dois números.
            if (A > B)
                Maior = A;              // Se A for maior, guarda A.
            else
                Maior = B;              // Senão, guarda B.

            // 03. Resultado
            Console.WriteLine("{0} é o maior dos dois números: {1} e {2}", Maior, A, B);

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".