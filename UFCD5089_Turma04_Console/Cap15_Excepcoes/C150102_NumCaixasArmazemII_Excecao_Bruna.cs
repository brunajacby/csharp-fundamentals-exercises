//*****************************************************************************
// Capítulo 15 - Exceções
//*****************************************************************************
// Problema:
//
// Faça um programa que recebe o número de caixas de um armazém
// e apresenta-o no terminal.
//
//*****************************************************************************
//
//  Tratamento de Excepções
//
//
//  try {
//      // Conjunto de instruções que podem originar erros de
//      // execução.
//      }
//  catch(ClasseExcepcao1 e1)
//      {
//      // Código a ser executado quando ocorre a excepção
//
//      }
//  catch(ClasseExcepcao2 e2)
//      {
//      // Código a ser executado quando ocorre a excepção
//
//      }
//  catch(ClasseExcepcao3 e3)
//      {
//      // Código a ser executado quando ocorre a excepção
//
//      }
//  ...
//  catch(Exception e3)
//      {
//      // Código a ser executado quando ocorre a excepção
//
//      }
//  [ finally
//      {
//       Código que é executado em todas as situação.
//      }
//  ]
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap15_Excepcoes
{
    internal class C150102_NumCaixasArmazemII_Excepcao_Bruna
    {
        //**************************************
        // Função principal do programa
        //**************************************
        public static void MainC150102(string[] args)
        {
            // Dados
            string numCaixasS = "";
            int numCaixasI = 0;

            // Algoritmo
            Console.Write("Quantas caixas tem o armazém? ");
            numCaixasS = Console.ReadLine();

            try
            {
                numCaixasI = Convert.ToInt32(numCaixasS);
                Console.WriteLine("Número de caixas no armazém: "
                    + numCaixasI + ".");
            }
            catch (System.FormatException e)
            {
                Console.WriteLine("Erro: não inseriu valor numérico!");
                Console.WriteLine("Mensagem: " + e.Message);
                // "e.Messagem" - Mensagem de erro
                Console.WriteLine("Source: " + e.Source);
                // "e.Source" - Objeto fonte de erro
                Console.WriteLine("Stack trace" + e.StackTrace);
            }
            catch (Exception e)
            {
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
    } //Fim da classe "C150102_NumCaixasArmazemII_Excepcao_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".