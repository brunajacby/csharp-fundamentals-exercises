// Capítulo 5 - Exercício 04 - Pitágoras
//
//************************************************************
//
// Enunciado: elabore um programa que
// calcule a hipotenusa de um triângulo retângulo,
// conhecendo as medidas dos seus catetos.
//
//************************************************************
//
// Top-Down Approach:
//
// 1. Ler as medidas dos dois catetos.
// 2. Calcular a hipotenusa, aplicando
//    o teorema de Pitágoras.
// 3. Imprimir a medida da hipotenusa.
//
//************************************************************
//
// Pseudo-código:
//
// Ler(C1,C2)
//
// H:=Sqrt(C1^2 + C2^2)
//
// Escrever("Hipotenusa= ", H)
//
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Exercicios05
{
    internal class UFCD_ALG_ExercicioPitagoras_Bruna
    {
        static void MainEx06(string[] args)
        {
            // Apresenta a mensagem para inserir a medida de um cateto.
            Console.WriteLine("Medida de um cateto? ");
            double C1 = Convert.ToDouble(Console.ReadLine());

            // Apresenta a mensagem para inserir a medida do outro cateto.
            Console.WriteLine("Medida do outro cateto? ");
            double C2 = Convert.ToDouble(Console.ReadLine());

            // Calcula a hipotenusa, aplicando o teorema de Pitágoras.
            double H = Math.Sqrt(Math.Pow(C1, 2) + Math.Pow(C2, 2));

            Console.Write("Hipotenusa= {0}", H);

            Console.ReadLine();
        }// Fim da função Main
    }// Fim da classe UFCD_ALG_ExercicioPitagoras_Bruna
}// Fim do namespace UFCD5089_Turma04_Console.Exercicios05
