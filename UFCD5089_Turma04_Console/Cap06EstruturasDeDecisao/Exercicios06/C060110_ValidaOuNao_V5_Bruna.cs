//***************************************************************************
//* Capítulo 06 - Estruturas de Decisão
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que leia a nota final de um aluno
//*     (escala de 0 a 20) e indique se o módulo ficou validado.
//*
//*     O módulo é validado se a nota final for igual ou superior
//*     a 9,5 valores.
//*
//*  Versão 5.0 - Operadores ternários encadeados.
//*             - Validação da gama da nota (0 a 20).
//*
//***************************************************************************
//* Solução:
//* 01. Dados.
//*       Entrada(s):
//*           - NotaFinal - nota final do aluno (float)
//*       Saída(s):
//*           - mensagem - resultado da validação (string):
//*             - "Nota inválida! Número negativo."     (nota < 0)
//*             - "NAO VALIDADO!"                       (0 <= nota < 9,5)
//*             - "VALIDADO!"                           (9,5 <= nota <= 20)
//*             - "Nota inválida! Número maior que 20." (nota > 20)
//*
//* 02. Algoritmo.
//*       02.01 Obter a nota final do utilizador.
//*       02.02 Determinar a mensagem com ternários encadeados.
//*       02.03 Apresentar o resultado.
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06
{
    internal class C060110_ValidaOuNao_V05_Bruna
    {
        // Função principal do programa.
        public static void MainC060110(string[] args)
        {
            // 01. Dados
            float NotaFinal = 0.0f;     // Nota final introduzida pelo utilizador.
            string mensagem = "";       // Resultado da validação.

            // 02. Algoritmo
            // 02.01 Obter a nota final do utilizador.
            Console.Write("Digite a Nota Final (use vírgula como separador decimal): ");
            NotaFinal = (float)Convert.ToDouble(Console.ReadLine());

            // 02.02 Determinar a mensagem com ternários encadeados.
            //       As condições são testadas por ordem; a primeira
            //       verdadeira define a mensagem.
            mensagem = (NotaFinal < 0.0f) ? "Nota inválida! Número negativo."
                     : (NotaFinal < 9.5f) ? "NAO VALIDADO!"
                     : (NotaFinal <= 20.0f) ? "VALIDADO!"
                     : "Nota inválida! Número maior que 20.";

            // 02.03 Apresentar o resultado.
            Console.WriteLine($"Resultado: {mensagem}");

        } // Fim da função principal do programa.

    } // Fim da classe "C060110_ValidaOuNao_V05_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06".