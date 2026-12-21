//*****************************************************
//* Capítulo 5 - Exercício 06 - Conversão de Graus
//*****************************************************
//* Enunciado: elabore um programa que
//*      converta graus Fahrenheit em Celsius.
//*
//*              C=(F-32)/1,8
//*
//*****************************************************
//* Top-Down Approach:
//*      1. Ler a temperatura em graus Fahrenheit.
//*      2. Converter para Celsius, aplicando a fórmula.
//*      3. Imprimir a temperatura em graus Celsius.
//*****************************************************
//* Pseudo-código:
//*
//* Ler(F)
//* C:=  (F-32)/1.8
//* Escrever(F, " graus Fahrenheit = ", C,
//*        " graus Celsius")
//*****************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Exercicios05
{
    internal class UFCD_ALG_ExercicioConversaoDeGraus_Bruna
    {
        static void MainEx03(string[] args)
        {
            // Apresenta a mensagem para inserir a temperatura em graus Fahrenheit.
            Console.Write("Digite a temperatura em graus Fahrenheit -> ");
            double F = Convert.ToDouble(Console.ReadLine());

            // Converte para Celsius, aplicando a fórmula.
            double C = (F - 32) / 1.8;

            // Apresenta o resultado da conversão.
            Console.Write("{0:F1} graus Fahrenheit={1:F1} graus" +
                          " Celsius", F, C);
            Console.ReadLine();

        } // Fim da função Main
    }// Fim da classe UFCD_ALG_ExercicioConversaoDeGraus_Bruna
}// Fim do namespace UFCD5089_Turma04_Console.Exercicios05