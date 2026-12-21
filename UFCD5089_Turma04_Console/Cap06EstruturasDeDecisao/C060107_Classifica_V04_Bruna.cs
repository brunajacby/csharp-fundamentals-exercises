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
//*  Versão 4.0 - "switch" com encadeamento de casos (fall-through)
//*               através de "goto case" - "linha de montagem".
//*               A partir da nota escolhida, são apresentadas todas
//*               as classificações seguintes até "Excelente!".
//*             - Validação da entrada (vazia ou com mais de um carácter).
//*
//***************************************************************************
//* Solução:
//* 01. Dados.
//*       Entrada(s):
//*           - notaFinal - nota final do aluno (char)
//*       Saída(s):
//*           - mensagem - classificação(ões) qualitativa(s) (string)
//*
//* 02. Algoritmo.
//*       02.01 Obter a nota final do utilizador.
//*       02.02 Entrar no "case" da nota e seguir, com "goto case",
//*             pelos casos seguintes, apresentando cada classificação.
//*       02.03 Se a nota for inválida, apresentar mensagem de erro.
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06
{
    internal class C060107_Classifica_V04_Bruna
    {
        // Função principal do programa.
        public static void MainC060107(string[] args)
        {
            // 01. Dados
            char notaFinal = '\0';  // Nota final introduzida pelo utilizador.
            string mensagem = "";   // Classificação qualitativa a apresentar.

            // 02. Algoritmo
            // 02.01 Obter a nota final do utilizador.
            Console.Write("Digite a nota final (1 a 5): ");
            string entrada = Console.ReadLine();

            // Só aceita exatamente um carácter; caso contrário fica '\0'
            // e cai no "default" (nota inválida).
            if (!string.IsNullOrEmpty(entrada) && entrada.Length == 1)
            {
                notaFinal = entrada[0];
            }

            // 02.02 "switch" como instrução de fall-through (sem break)
            //       - Linha de montagem.
            switch (notaFinal)
            {
                case '1':
                    mensagem = "Mau!";
                    Console.WriteLine(mensagem);
                    goto case '2';  // Continua para o caso seguinte.

                case '2':
                    mensagem = "Insuficiente!";
                    Console.WriteLine(mensagem);
                    goto case '3';

                case '3':
                    mensagem = "Satisfaz!";
                    Console.WriteLine(mensagem);
                    goto case '4';

                case '4':
                    mensagem = "Bom!";
                    Console.WriteLine(mensagem);
                    goto case '5';

                case '5':
                    mensagem = "Excelente!";
                    Console.WriteLine(mensagem);
                    break;          // Fim da linha de montagem.

                default:    // 02.03 Entrada vazia, com vários caracteres ou fora de '1' a '5'.
                    mensagem = "Nota inválida! Digite um valor entre 1 e 5.";
                    Console.WriteLine(mensagem);
                    break;
            } // Fim do "switch".

        } // Fim da função principal do programa.

    } // Fim da classe "C060107_Classifica_V04_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06".