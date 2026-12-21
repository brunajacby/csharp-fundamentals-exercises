//**********************************************************************************
// Capítulo 6 - Exercício 06 - Operador Ternário (versão com "switch")
//**********************************************************************************
// Enunciado: elabore um programa que imprima a mensagem
// "Parabéns", se a classificação do exame que um aluno
// realizou for igual ou superior a
// dez, e "Marque um novo exame", no caso contrário.
//**********************************************************************************
// Top-Down Approach:
//      1. Ler a nota do exame.
//      2. Imprimir a mensagem correspondente usando
//         uma instrução de seleção "switch".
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

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicio_0602
{
    internal class UFCD_ALG_OperadorTernario_Bruna
    {
        // Função principal do programa.
        static void MainEx060206(string[] args)
        {
            // 01. Dados
            Console.Write("Nota do exame -> ");
            int Nota = Convert.ToInt16(Console.ReadLine());

            // 02. Algoritmo
            // Instrução de seleção "switch": avalia se a nota é 10 ou mais.
            switch (Nota >= 10)
            {
                case true:                  // Nota igual ou superior a 10.
                    Console.WriteLine("Parabéns"); break;
                default:                    // Nota inferior a 10.
                    Console.WriteLine("Marque novo exame"); break;
            } // Fim do "switch".

            Console.ReadLine();             // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".