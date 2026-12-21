//**********************************************************************************
// Capítulo 6 - Exercício 05 - Maior de Três (versão com "switch")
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

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicio_0602
{
    internal class UFCD_ALG_MaiorDeTres_Bruna
    {
        // Função principal do programa.
        static void MainEx060205(string[] args)
        {
            // 01. Dados
            Console.Write("Digite o primeiro número -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o terceiro número -> ");
            double C = Convert.ToDouble(Console.ReadLine());

            double Maior;               // Guarda o maior dos três números.

            // 02. Algoritmo
            // Primeiro "switch": compara A com B.
            switch (A > B)
            {
                case true:
                    // A é maior que B. Agora compara A com C.
                    switch (A > C)
                    {
                        case true:
                            Maior = A; break;
                        default:
                            Maior = C; break;
                    }
                    break;
                default:
                    // B é maior ou igual a A. Agora compara B com C.
                    switch (B > C)
                    {
                        case true:
                            Maior = B; break;
                        default:
                            Maior = C; break;
                    }
                    break;
            } // Fim do "switch" externo.

            // 03. Resultado
            Console.WriteLine("{0} é o maior de {1}, {2}, {3}.", Maior, A, B, C);

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".