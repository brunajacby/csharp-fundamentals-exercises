//***********************************************************************************
// Capítulo 07 - Estruturas de Ciclo, ou de Repetição ou de Iteração
//***********************************************************************************
// Enunciado do Problema:
//
//      Faça um programa que permite simular a subida de 10
//      degraus de uma calçada portuguesa como uma criança.
//
//      Versão 01 - Sem utilização de qualquer instrução de ciclo.
//
//      Versão 02 - Com utilização de um instrução de ciclo "for", mas 
//                  com uma solução incorreta, pois mantém-se no primeiro
//                  degrau.
//
//      Versão 03 - Com utilização de um instrução de ciclo "for", mas 
//                  com uma solução correta, pois o degrau varia com a 
//                  variável contadora do ciclo.
//
//***********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo
{
    internal class C0703_Ex03SubirDezDegrausV3_Bruna
    {
        // Função principal do programa.
        public static void MainC0703(string[] args)
        {
            // Declaração e inicialização da variável contadora de degraus.
            int ContaDegrau = 0;

            //Primeiro ciclo com a variável contadora e inicializada fora do ciclo
            Console.WriteLine("Primeiro ciclo:\n");
            for (ContaDegrau = 1; ContaDegrau < 11; ContaDegrau++)
            {
                //Simulação da subida de 10 degraus de uma
                //calçada portuguesa como uma criança.
                Console.WriteLine($"Levantar o pé esquerdo e pousar no degrau {ContaDegrau}.");
                Console.WriteLine($"Levantar o pé direito e pousar no degrau {ContaDegrau}.\n");
            }

            Console.WriteLine($"Último valor da variável contadora de degraus: {ContaDegrau}.\n");

            //Melhor solução - melhor aproveitamento da memória.
            //Segundo ciclo com a variável contadora e inicializada dentro do ciclo
            Console.WriteLine("\n Segundo ciclo:");
            for (int ContaDegrau2 = 1; ContaDegrau2 < 11; ContaDegrau2++)
            {
                //Simulação da subida de 10 degraus de uma
                //calçada portuguesa como uma criança.
                Console.WriteLine($"Levantar o pé esquerdo e pousar no degrau {ContaDegrau2}.");
                Console.WriteLine($"Levantar o pé direito e pousar no degrau {ContaDegrau2}.\n");
            }

            //Console.WriteLine($"Último valor da variável contadora de degraus: {ContaDegrau2}.\n")

        }//Fim da função Main.
    }// Fim da classe "C0703_Ex03SubirDezDegrausV3_Bruna"
}//Fim do namespace "UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo"
