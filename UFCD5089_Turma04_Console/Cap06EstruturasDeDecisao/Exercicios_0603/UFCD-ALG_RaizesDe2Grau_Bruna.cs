//**********************************************************************************
// Capítulo 6 - Exercício 04 -
//      Raízes de uma equação de segundo grau (versão com operador condicional)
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

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios_0603
{
    internal class UFCD_ALG_RaizesDe2Grau_Bruna
    {
        // Função principal do programa.
        static void MainEx060304(string[] args)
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

            // Operador condicional encadeado:
            //      Disc > 0  -> duas raízes diferentes;
            //      Disc == 0 -> uma raiz dupla;
            //      Disc < 0  -> raízes imaginárias.
            string Msg = (Disc > 0)
                ? "x1=" + ((-B + Math.Sqrt(Disc)) / (2 * A)).ToString("F2") + "\n" +
                  "x2=" + ((-B - Math.Sqrt(Disc)) / (2 * A)).ToString("F2")
                : (Disc == 0)
                    ? "x1=x2 " + (-B / (2 * A))
                    : "Raízes imaginárias!";

            // 03. Resultado
            Console.WriteLine(Msg);
            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".
