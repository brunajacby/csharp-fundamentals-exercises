//*****************************************************************************
// Capítulo 15 - Exceções
//*****************************************************************************
// Problema:
//
// Faça um programa que recebe dois números e apresenta o seu quociente.
//
//*****************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap15_Excepcoes
{
    internal class C150107_DividePorZero_Intro_Bruna
    {
        //**************************************
        // Função principal do programa
        //**************************************
        public static void MainC150107(string[] args)
        {
            // Dados
            int numerador = 0, denominador = 0;

            // Algoritmo
            Console.Write("Insira o numerador: ");
            numerador = Convert.ToInt32(Console.ReadLine());

            Console.Write("Insira o denominador: ");
            denominador = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Resultado: " + (numerador / denominador) + ".");

        } // Fim da função Main().
    } //Fim da classe "C150107_DividePorZero_Intro_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".