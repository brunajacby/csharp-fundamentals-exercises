//*****************************************************************
//* Capítulo 5 - Exercício 08 - Despesa Média 
//****************************************************************
// Enunciado: elabore um programa que calcule
// a despesa diária média que um turista
// despendeu numa viagem de quatro dias
// ao Porto, sabendo que cada dia
// gastou mais 20% do que no dia anterior.
//
//************************************************************
//
// Top-Down Approach:
//
// 1. Ler a despesa do primeiro dia.
// 2. Calcular a despesa do 2.º, 3.º e 4.º dias.
// 3. Adicionar as despesas de quatro
//    dias e dividir por 4.
// 4. Imprimir a despesa média diária.
//
//************************************************************
//
// Pseudo-código:
//
// Ler(D1)
//
// D2:=D1*(1+Aumento/100)
//
// D3:=D2*(1+Aumento/100)
//
// D4:=D3*(1+Aumento/100)
//
// Dmedia:=(D1+D2+D3+D4)/4
//
// Escrever("Despesa média diária=", Dmedia, " euros")
//
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Exercicios05
{
    internal class UFCD_ALG_ExercicioDespesaMedia_Bruna
    {
        static void MainEx05(string[] args)
        {
            // Apresenta a mensagem para inserir a despesa do primeiro dia.
            Console.Write("Digite a despesa do primeiro dia -> ");
            double D1 = Convert.ToDouble(Console.ReadLine());

            // Aplica três aumentos de 10% à despesa.
            double Aumento = 10;   // Aumento de 10%
            double D2 = D1 * (1 + Aumento / 100);
            double D3 = D2 * (1 + Aumento / 100);
            double D4 = D3 * (1 + Aumento / 100);

            // Calcula a média.
            double Dmedia = (D1 + D2 + D3 + D4) / 4;

            // Apresenta o resultado da despesa média.
            Console.WriteLine("Despesa média diária {0:F2} euros", Dmedia);

            Console.ReadLine();
        }// Fim da função Main
    }// Fim da classe UFCD_ALG_ExercicioDespesaMedia_Bruna
}// Fim do namespace UFCD5089_Turma04_Console.Exercicios05