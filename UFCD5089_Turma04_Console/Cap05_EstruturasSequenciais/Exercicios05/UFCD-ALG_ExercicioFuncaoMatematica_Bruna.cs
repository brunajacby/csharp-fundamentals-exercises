// Capítulo 5 - Exercício 01 - Função Matemática
//*****************************************************
// Enunciado: elabore um programa que calcule
// a seguinte função matemática para
// valores reais positivos de x e y
// introduzidos pelo utilizador.
//
// f(x,y) = (y+raizq(modulo(2x+10)))/2x
//*****************************************************
// Top-Down Approach:
//
// 1. Ler x e y.
// 2. Transformar a função numa expressão de computação.
// 3. Calcular a função para x e y.
// 4. Imprimir o valor da função.
//
// Pseudo-código:
//
// Ler(x,y)
// F:=(Y+Sqrt(Abs(2*x+10)))/(2*x)
// Escrever("F(",x,",",y,"=",F)
//*****************************************************

using System;

namespace S01
{
    class FuncaoMatematica
    {
        static void MainEx01(string[] args)
        {
            // Ler x e y.
            Console.Write("Digite o valor de x= ");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor de y= ");
            double y = Convert.ToDouble(Console.ReadLine());

            // Transformar a função.
            double f = (y + Math.Sqrt(Math.Abs(2 * x + 10))) / (2 * x);

            // Imprimir o valor da função.
            Console.WriteLine($"F({x}, {y}) = {f}");

        } // Fim da função Main
    } // Fim da classe FuncaoMatematica
} // fim do namespace S01