//********************************************************************
//* Capítulo 10 - Funções em Programação. Análise Top-Down.
//********************************************************************
//* 10.09 Recursividade
//*
//*     Função recursiva é uma função que se chama a si própria.
//*
//* Fatorial - Aproximação Iterativa
//*
//* 0! = 1
//* 1! = 1
//* 2! = 2 x 1 = 2
//* 3! = 3 x 2 x 1 = 6
//* 4! = 4 x 3 x 2 x 1 = 24
//*
//* Fatorial - Aproximação Recursiva
//*
//* 0! = 1
//* 1! = 1
//* 2! = 2 x 1 = 2 x 1! = 2 x 1 = 2
//* 3! = 3 x 2 x 1 = 3 x 2! = 3 x 2 x 1! = 3 x 2 x 1 = 6
//* 4! = 4 x 3 x 2 x 1 = 4 x 3! = 4 x 3 x 2! = 4 x 3 x 2 x 1! = 24
//*
//***********************************************************************


using System;
using System.Collections.Generic;
using System.Text;

namespace UFCD5089_Turma04_Console.Cap10_Funcoes
{
    internal class C100206_Ex06_Recursividade_Bruna
    {

        //****************************************************
        //* Função "Fatorial_iterativo()" - Melhor performance
        //****************************************************
        public static long fatorial_iterativo(int numero)
        {
            long resultado = 1;

            for (int contador = numero; contador > 1; contador--)
            {
                resultado = resultado * contador;
            }

            return resultado;

        } // Fim da função "fatorial_iterativo()".

        //***********************************************
        //* Função "fatorial_recursivo()"
        //***********************************************
        public static long fatorial_recursivo(int numero)
        {
            long resultado = 1;

            if (numero == 0)
            {
                resultado = 1;
            }
            else
            {
                resultado = numero * fatorial_recursivo(numero - 1);
                //  4  x 3! <= 24
                //  3  x 2! <= 6
                //  2  x 1! <= 2
                //  1  x 0! <= 1
            }

            return resultado;

        } // Fim da função "fatorial_recursivo".


        //***********************************************
        //* Função Principal do Programa
        //***********************************************
        public static void Main(string[] args)
        {
            // 01. Dados Locais da Função
            int numero = 0;
            long fatorial_it = 0, fatorial_rec = 0;

            // 02. Algoritmo
            Console.Write("Insira um número inteiro: ");
            numero = Convert.ToInt32(Console.ReadLine());

            fatorial_it = fatorial_iterativo(numero);
            fatorial_rec = fatorial_recursivo(numero);

            Console.WriteLine($"Fatorial - Método Iterativo: {fatorial_it}.");
            Console.WriteLine($"Fatorial - Método Recursivo: {fatorial_rec}.");

        }
    }
}
