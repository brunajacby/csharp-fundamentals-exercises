using System;
using System.Collections.Generic;
using System.Text;

namespace UFCD5089_Turma04_Console.Cap10_Funcoes
{
    internal class C100205_Ex05_PassagemRef_Bruna
    {

        //***********************************************
        //* Função "trocaDeValor()"
        //***********************************************
        public static void trocaDeValores(ref int valor1, ref int valor2)
        {
            // 01. Dados locais da função.
            int copoVazio = 0;

            // 02. Algoritmo
            Console.WriteLine("\nDentro da função \"trocaDeValores()\": ");
            Console.Write("\nAntes da troca: ");
            Console.WriteLine($"Valor1: {valor1}; Valor2: {valor2}.");

            copoVazio = valor1;
            valor1 = valor2;
            valor2 = copoVazio;

            Console.WriteLine("\nDentro da função \"trocaDeValores()\": ");
            Console.Write("\nDepois da troca: ");
            Console.WriteLine($"Valor1: {valor1}; Valor2: {valor2}.");

        } // Fim da função "trocaDeValores()".

        //***********************************************
        //* Função Principal do Programa
        //***********************************************
        public static void Main(string[] args)
        {
            // 01. Dados locais da função.
            int valor1_m = 10, valor2_m = 20;

            // 02. Algoritmo
            Console.WriteLine("\nDentro da função \"Main()\": ");
            Console.Write("\nAntes da troca: ");
            Console.WriteLine($"Valor1: {valor1_m}; Valor2: {valor2_m}.");

            trocaDeValores(ref valor1_m, ref valor2_m); // Passagem de Argumentos por Referencia.

            Console.WriteLine("\nDentro da função \"Main()\": ");
            Console.Write("\nDepois da troca: ");
            Console.WriteLine($"Valor1: {valor1_m}; Valor2: {valor2_m}.");
            Console.ReadLine();

        } // Fim da função "Main()".


    } // Fim da classe "C100205_Ex05_PassagemRef_Bruna".

} // Fim do namespace.
