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
    internal class C150108_DividePorZero_Tratado_Bruna
    {
        //**************************************
        // Função principal do programa
        //**************************************
        public static void MainC150108(string[] args)
        {
            // Dados
            int numerador = 0, denominador = 0;

            // Algoritmo
            try
            {
                Console.Write("Insira o numerador: ");
                numerador = Convert.ToInt32(Console.ReadLine());

                Console.Write("Insira o denominador: ");
                denominador = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Resultado: " + (numerador / denominador) + ".");
            }
            catch (System.DivideByZeroException e )
            {
                Console.WriteLine("Erro: divisão por zero.");
                Console.WriteLine(e.Message);

                Console.WriteLine("Erro: imprevisto!");
                Console.WriteLine("Mensagem: " + e.Message);
                // "e.Messagem" - Mensagem de erro
                Console.WriteLine("Source: " + e.Source);
                // "e.Source" - Objeto fonte de erro
                Console.WriteLine("Stack trace" + e.StackTrace);

            }
            finally
            {
                Console.WriteLine("Programa concluído!");
            }

        } // Fim da função Main().
    } //Fim da classe "C150108_DividePorZero_Tratado_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".