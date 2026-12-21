//**********************************************************************************
// Capítulo 6 - Exercício 05 - Maior de Três
//**********************************************************************************
// Enunciado: elabore um programa que obtenha e imprime o maior
// de três números diferentes.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler três números.
//      2. Determinar o maior, comparando os números, dois a dois.
//      3. Imprimir o maior.
//**********************************************************************************
// Pseudo-código:
// Ler(A, B, C)
// Se A > B
//      Então
//          Se A > C
//              Então Maior := A
//              Senão Maior := C
//          FimSe
//      Senão
//          Se B > C
//              Então Maior := B
//              Senão Maior := C
//          FimSe
// FimSe
// Escrever(Maior)
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06
{
    internal class UFCD_ALG_MaiorDeTres_Bruna
    {
        // Função principal do programa.
        static void MainEx060105(string[] args)
        {
            // 01. Dados
            // 1. Pede o primeiro número.
            Console.Write("Digite o primeiro número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            // 2. Pede o segundo número.
            Console.Write("Digite o segundo número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            // 3. Pede o terceiro número.
            Console.Write("Digite o terceiro número -> ");
            double C = Convert.ToDouble(Console.ReadLine());

            double Maior;               // Guarda o maior dos três números.

            // 02. Algoritmo
            // Compara os números dois a dois.
            if (A > B)
                if (A > C)
                    Maior = A;          // A é maior que B e que C.
                else
                    Maior = C;          // C é maior que A (e A já era maior que B).
            else
                if (B > C)
                    Maior = B;          // B é maior que A e que C.
                else
                    Maior = C;          // C é maior que B (e B já era maior ou igual a A).

            // 03. Resultado
            Console.WriteLine("{0} é o maior de {1}, {2}, {3}.", Maior, A, B, C);

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".