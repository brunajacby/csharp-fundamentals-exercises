// Capítulo 5 - Exercício 03 - Capital Acumulado
//
// Enunciado: elabore um programa que
// calcule o capital que resulta da capitalização
// composta de juros, durante dois anos,
// à taxa de juro anual de 1%.
//
// Top-Down Approach:
//
// 1. Ler o montante do capital inicial.
// 2. Ler a taxa anual de juro.
// 3. Calcular o capital acumulado.
// 4. Escrever o valor do capital acumulado.
//
// Pseudo-código:
//
// Ler(X,I)
// Capacumulado:=X*(1+(I/100))^2
// Escrever(X, " euros capitalizado durante 2 anos
// à taxa anual de ",I,
// "% resultam em ",Capacumulado, " euros")
//
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Exercicios05
{
    internal class UFCD_ALG_ExercicioCapitalAcumulado_Bruna
    {
        static void MainEX02(string[] args)
        {
            // Apresenta a mensagem para inserir o capital inicial.
            Console.WriteLine("Digite o capital inicial ");
            double X = Convert.ToDouble(Console.ReadLine());

            // Apresenta a mensagem para inserir a taxa anual de juro.
            Console.WriteLine("Digite a taxa anual de juro (%) ");
            double I = Convert.ToDouble(Console.ReadLine());

            // Calcula o capital acumulado.
            double CapAcumulado = X * Math.Pow(1 + I / 100, 2);

            // Apresenta o resultado do capital acumulado.
            Console.Write("{0} euros capitalizado durante 2 anos à taxa anual de {1}%", X, I);
            Console.WriteLine("resultam em {0} euros", CapAcumulado);

            Console.ReadLine();
        } // Fim da função Main
    } // Fim da classe UFCD_ALG_ExercicioCapitalAcumulado_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Exercicios05