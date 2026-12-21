//**********************************************************************************
// Capítulo 6 - Exercício 04 -
//      Raízes de uma equação de segundo grau (versão com "switch")
//**********************************************************************************
// Enunciado: elabore um programa que calcule as raízes reais
// de uma equação de 2.º grau: ax2+bx+c=0.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler os coeficientes a, b e c.
//      2. Calcular o discriminante.
//      3. Se o discriminante for maior ou igual a zero, aplicar a
//         fórmula resolvente para calcular as raízes da equação.
//      4. Se o discriminante for menor que zero, imprimir uma
//         mensagem a informar que as raízes são imaginárias.
//      5. Imprimir as raízes ou uma mensagem.
//**********************************************************************************
// Pseudo-código:
// Ler(A, B, C)
// Disc := B^2 - 4*A*C
// Se Disc > 0
//      Então Escrever("x1=", (-B + Sqrt(Disc)) / (2*A))
//            Escrever("x2=", (-B - Sqrt(Disc)) / (2*A))
//      Senão
//          Se Disc = 0
//              Então Escrever("x1=x2=", (-B / (2*A)))
//              Senão Escrever("Raízes imaginárias!")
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
    internal class UFCD_ALG_RaizesDe2Grau_Bruna
    {
        // Função principal do programa.
        static void MainEx060204(string[] args)
        {
            // 01. Dados
            Console.Write("Digite o coeficiente de x^2 -> ");
            double A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o coeficiente de x -> ");
            double B = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o coeficiente independente -> ");
            double C = Convert.ToDouble(Console.ReadLine());

            // 02. Algoritmo
            // Calcula o discriminante: B^2 - 4*A*C.
            double Disc = Math.Pow(B, 2) - 4 * A * C;

            // Primeiro "switch": o discriminante é positivo?
            switch (Disc > 0)
            {
                case true:
                    // Duas raízes reais diferentes. "F2" mostra 2 casas decimais.
                    Console.WriteLine("x1={0:F2}", (-B + Math.Sqrt(Disc)) / (2 * A));
                    Console.WriteLine("x2={0:F2}", (-B - Math.Sqrt(Disc)) / (2 * A));
                    break;
                default:
                    {
                        // Segundo "switch" (encadeado): o discriminante é zero?
                        switch (Disc == 0)
                        {
                            case true:
                                Console.WriteLine("x1=x2 {0} ", -B / (2 * A));   // Uma raiz dupla.
                                break;
                            default:
                                Console.WriteLine("Raízes imaginárias!");         // Sem raízes reais.
                                break;
                        } // Fim do "switch" interno.
                        break;
                    }
            } // Fim do "switch" externo.

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".