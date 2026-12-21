//***************************************************************************
//* Capítulo 06 - Estruturas de Decisão
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que leia a nota final de um aluno
//*     (valor de 1 a 5) e apresente a classificação
//*     qualitativa correspondente:
//*     1 - Mau;
//*     2 - Insuficiente;
//*     3 - Satisfaz;
//*     4 - Bom;
//*     5 - Excelente.
//*
//*  Versão 2.0 - Utilização da estrutura de decisão múltipla "switch".
//*
//*  Versão 3.0 - Leitura da nota como carácter ("char").
//*
//***************************************************************************
//* Solução:
//* 01. Dados.
//*       Entrada(s):
//*           - notaFinal - nota final do aluno (char)
//*       Saída(s):
//*           - mensagem - classificação qualitativa (string)
//*
//* 02. Algoritmo.
//*       02.01 Obter a nota final do utilizador.
//*       02.02 Determinar a classificação com o "switch".
//*       02.03 Apresentar a classificação.
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06
{
    internal class C060106_Classifica_V03_Bruna
    {
        // Função principal do programa.
        public static void MainC060106(string[] args)
        {
            // 01. Dados
            char notaFinal = '\0';  // Nota final introduzida pelo utilizador.
            string mensagem = "";   // Classificação qualitativa a apresentar.

            // 02. Algoritmo
            // 02.01 Obter a nota final do utilizador.
            Console.Write("Digite a nota final (1 a 5): ");
            notaFinal = Convert.ToChar(Console.ReadLine());

            // 02.02 Determinar a classificação com o "switch".
            switch (notaFinal)
            {
                case '1':
                    mensagem = "Mau!";
                    break;

                case '2':
                    mensagem = "Insuficiente!";
                    break;

                case '3':
                    mensagem = "Satisfaz!";
                    break;

                case '4':
                    mensagem = "Bom!";
                    break;

                case '5':
                    mensagem = "Excelente!";
                    break;

                default:    // Qualquer carácter que não seja de '1' a '5'.
                    mensagem = "Nota inválida! Digite um valor entre 1 e 5.";
                    break;
            } // Fim do "switch".

            // 02.03 Apresentar a classificação.
            Console.WriteLine(mensagem);

        } // Fim da função principal do programa.

    } // Fim da classe "C060106_Classifica_V03_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06".