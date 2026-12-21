
//*****************************************************************
//* Capítulo 5 - Exercício 07 - Classificação Final dos Alunos
//****************************************************************
// Enunciado: a classificação final dos alunos
// de Programação I a média aritmética
// de três testes, arredondada a zero
// casas decimais. Elabore um programa
// que calcule e imprima a classificação final do aluno.
//
//**************************************************************
//
// Top-Down Approach:
//
// 1. Ler o nome do aluno e as notas dos três testes.
//
// 2. Calcular a média aritmética das três notas.
//
// 3. Imprimir a média arredondada a zero casas decimais.
//
//**************************************************************
//
// Pseudo-código:
//
// Ler(Nome)
//
// Ler(T1, T2, T3)
//
// Final:=(T1+T2+T3)/3
//
// Escrever(Nome,
// " obteve ", Arred(Final,0), " valores")
//
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Exercicios05
{
    internal class UFCD_ALG_ExercicioClassificacaoFinalDosAlunos_Bruna
    {
        static void MainEx04(string[] args)
        {
            // Apresenta a mensagem para inserir o nome do aluno.
            Console.Write("Digite o nome do aluno ");
            string Nome = Console.ReadLine();

            // Apresenta a mensagem para inserir a nota do teste 1.
            Console.Write("Digite a nota do teste 1 ");
            double T1 = Convert.ToDouble(Console.ReadLine());

            // Apresenta a mensagem para inserir a nota do teste 2.
            Console.Write("Digite a nota do teste 2 ");
            double T2 = Convert.ToDouble(Console.ReadLine());

            // Apresenta a mensagem para inserir a nota do teste 3.
            Console.Write("Digite a nota do teste 3 ");
            double T3 = Convert.ToDouble(Console.ReadLine());

            // Calcula a média aritmética das três notas.
            double Final = (T1 + T2 + T3) / 3;

            // Apresenta o resultado da média arredondada.
            Console.WriteLine("{0} obteve {1} valores", Nome, Math.Round(Final, 0));

            Console.ReadLine();
        }// Fim da função Main
    }// Fim da classe UFCD_ALG_ExercicioClassificacaoFinalDosAlunos_Bruna
}// Fim do namespace UFCD5089_Turma04_Console.Exercicios05
