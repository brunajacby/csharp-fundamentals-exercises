//**********************************************************************************
// Capítulo 07 - Estruturas de Ciclo, ou de Repetição ou de Iteração
//**********************************************************************************
//
//  Vários exemplos com o ciclo "For".
//
//***********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo
{
    internal class C0705_Ex05EstudoDoCicloFor_Bruna
    {
        // Função principal do programa.
        public static void MainC0705(string[] args)
        {
            // 01. Dados

            // 02. Algoritmo

            // 02.01 Ciclo que apresenta os números de 1 a 10, variando de 1 em 1.
            Console.WriteLine("01. Ciclo que apresenta os números de 1 a 10, variando de 1 em 1:");
            for (int contador = 1;
                contador <= 10;
                contador++)
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.02 Ciclo que apresenta os números de 5 a 10, variando de 1 em 1.
            Console.WriteLine("02. Ciclo que apresenta os números de 5 a 10, variando de 1 em 1:");
            for (int contador = 5;
                contador <= 10;
                contador++)
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.03 Ciclo que apresenta os números de 5 a 17, variando de 1 em 1.
            Console.WriteLine("03. Ciclo que apresenta os números de 5 a 17, variando de 1 em 1:");
            for (int contador = 5;
                contador <= 17;
                contador++)
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.04 Ciclo que apresenta os números de 5 a 17, variando de 2 em 2.
            Console.WriteLine("04. Ciclo que apresenta os números de 5 a 17, variando de 2 em 2:");
            for (int contador = 5;
                contador <= 17;
                contador += 2)          // "+=" - operador aritmético de atribuição.
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.05 Ciclo que apresenta os números de 17 a 5, variando de 2 em 2.
            Console.WriteLine("05. Ciclo que apresenta os números de 17 a 5, variando de 2 em 2:");
            for (int contador = 17;
                contador >= 5;
                contador -= 2)          
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.06 Ciclo que apresenta os números de 12 a 7, variando de 1 em 1.
            Console.WriteLine("06. Ciclo que apresenta os números de 12 a 7, variando de 1 em 1:");
            for (int contador = 12;
                contador >= 7;
                contador--)             // "--" - operador de decremento.
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.07 Ciclo que apresenta os números de 1 a 1024, multiplicando de 2 em 2.
            Console.WriteLine("07. Ciclo que apresenta os números de 1 a 1024, multiplicando de 2 em 2:");
            for (int contador = 1;
                contador <= 1024;
                contador *= 2)          
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.08 Ciclo que apresenta os números de 1024 a 2, dividindo de 2 em 2.
            Console.WriteLine("08. Ciclo que apresenta os números de 1024 a 2, dividindo por 2:");
            for (int contador = 1024;
                contador >= 2;
                contador /= 2)          
            {
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.09 Ciclo que apresenta os números de 1 a 10, com exceção do 7.
            Console.WriteLine("09. Ciclo que apresenta os números de 1 a 10, com exceção do 7:");
            for (int contador = 1;
                contador <= 10;
                contador++)
            {
                if (contador == 7)      
                {
                    continue;
                }
                Console.Write($" {contador}");
            }
            Console.WriteLine(".\n");

            // 02.10 Ciclo que apresenta os números de 1 a 10, com interrupção no 6.
            Console.WriteLine("10. Ciclo que apresenta os números de 1 a 10, com interrupção no 6:");
            for (int contador = 1;
                contador <= 10;
                contador++)
            {
                Console.Write($" {contador}");

                if (contador == 6)
                {
                    break;              // "break" - instrução de controlo de ciclo.
                                        // Interrompe o ciclo.
                }
            }
            Console.WriteLine(".\n");
        } // Fim do Main
    } // Fim da classe "C0705_Ex05EstudoDoCicloFor_Bruna"
} // Fim do namespace "UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo"