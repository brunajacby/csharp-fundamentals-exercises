//*****************************************************************************
// Capítulo 15 - Exceções
//*****************************************************************************
// Problema:
//
// Faça um programa que recebe o número de caixas de um armazém
// e apresenta-o no terminal.
//
//******************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap15_Excepcoes
{
    internal class C150101_NumCaixasArmazem_Intro_Bruna
    {
        //**************************************
        // Função principal do programa
        //**************************************
        public static void MainC150101(string[] args)
        {
            // Dados
            string numCaixasS = "";
            int numCaixasI = 0;

            // Algoritmo
            Console.Write("Quantas caixas tem o armazém? ");
            numCaixasS = Console.ReadLine();

            numCaixasI = Convert.ToInt32(numCaixasS);
            // Mensagem:
            // System.FormatException:
            //     'Cadeia de caracteres de entrada com formato incorreto.'
            // ------
            // "System.FormatException" - Classe do objeto de exceção.

            Console.WriteLine("Número de caixas no armazém: " + numCaixasI + ".");

        } // Fim da função Main().
    } //Fim da classe "C150101_NumCaixasArmazem_Intro_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".