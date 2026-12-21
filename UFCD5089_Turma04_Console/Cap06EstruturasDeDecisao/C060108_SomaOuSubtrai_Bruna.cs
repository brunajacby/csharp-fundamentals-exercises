//***************************************************************************
//* Capítulo 06 - Estruturas de Decisão
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que leia dois números reais e um
//*     operador (+ ou -) e apresente o resultado da operação
//*     com duas casas decimais.
//*
//*     Se o operador não for válido, deve apresentar uma
//*     mensagem de erro.
//*
//*  Versão 1.0 - Utilização da estrutura de decisão múltipla "switch".
//*
//***************************************************************************
//* Solução:
//* 01. Dados.
//*       Entrada(s):
//*           - num1 - primeiro número (float)
//*           - num2 - segundo número (float)
//*           - operador - operação a realizar (char)
//*       Saída(s):
//*           - resultado - resultado da operação ou mensagem
//*             de erro (string)
//*
//* 02. Algoritmo.
//*       02.01 Obter os dois números e o operador.
//*       02.02 Calcular o resultado com o "switch".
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
    internal class C060108_SomaOuSubtrai_Bruna
    {
        // Função principal do programa.
        public static void MainC060108(string[] args)
        {
            // 01. Dados
            float num1 = 0.00f, num2 = 0.00f;   // Números introduzidos pelo utilizador.
            string resultado = "0";             // Resultado da operação (ou erro).
            char operador = '\0';               // Operador escolhido (+ ou -).

            // 02. Algoritmo
            // 02.01 Obter os dois números e o operador.
            Console.Write("Digite o primeiro número: ");
            num1 = (float)Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            num2 = (float)Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o operador (+ ou -): ");
            operador = Convert.ToChar(Console.ReadLine());

            // 02.02 Calcular o resultado com o "switch".
            switch (operador)
            {
                case '+':   // Soma.
                    resultado = (num1 + num2).ToString("F2");
                    break;

                case '-':   // Subtração.
                    resultado = (num1 - num2).ToString("F2");
                    break;

                default:    // Qualquer outro operador.
                    resultado = "Operador inválido!";
                    break;
            } // Fim do "switch".

            // 02.03 Apresentar o resultado.
            Console.WriteLine("Resultado: " + resultado + ".");

        } // Fim da função principal do programa.

    } // Fim da classe "C060108_SomaOuSubtrai_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06".