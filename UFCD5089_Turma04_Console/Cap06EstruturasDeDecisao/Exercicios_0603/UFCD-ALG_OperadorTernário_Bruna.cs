//**********************************************************************************
// Capítulo 6 - Exercício 06 - Operador Ternário
//**********************************************************************************
// Enunciado: elabore um programa que imprima a mensagem
// "Parabéns", se a classificação do exame que um aluno
// realizou for igual ou superior a
// dez, e "Marque um novo exame", no caso contrário.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler a nota do exame.
//      2. Imprimir a mensagem correspondente usando
//         um operador ternário.
//**********************************************************************************
// Pseudo-código:
//
// Ler(Nota)
// Se Nota >= 10
//      Então Escrever("Parabéns")
//      Senão Escrever("Marque novo exame")
// FimSe
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios_0603
{
    internal class UFCD_ALG_OperadorTernário_Bruna
    {
        // Função principal do programa.
        static void MainEx060306(string[] args)
        {
            // 01. Dados
            Console.Write("Nota do exame -> ");
            int Nota = Convert.ToInt16(Console.ReadLine());

            // 02. Algoritmo
            // Operador ternário: condição ? valor_se_verdadeiro : valor_se_falso
            Console.WriteLine(Nota >= 10 ? "Parabéns" : "Marque novo exame");

            Console.ReadLine();         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".