//**********************************************************************************
// Capítulo 07 - Estruturas de Ciclo, ou de Repetição ou de Iteração
//**********************************************************************************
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
//
//      Versão 03 - Com utilização de um instrução de ciclo "for", mas 
//                  com uma solução correta, pois o degrau varia com a 
//                  variável contadora do ciclo.
//
//      Versão 04 - Pedir ao utilizador para indicar o número de degraus a subir.
//
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo
{
    internal class C0704_Ex04SubirDezDegrausV4_Bruna
    {
        // Função principal do programa.
        public static void MainC0704(string[] args)
        {
            // Declaração e inicialização da variável contadora de degraus.
            // que irá armazenar o número de degraus a subir.
            int NumeroDegraus = 0;

            // Pedir ao utilizador para indicar o número de degraus a subir.
            Console.WriteLine("Quantos degraus quer subir?");
            NumeroDegraus = Convert.ToInt32(Console.ReadLine());

            //Melhor solução - melhor aproveitamento da memória.
            //Segundo ciclo com a variável contadora e inicializada dentro do ciclo
            for (int ContaDegrau = 1; ContaDegrau <= NumeroDegraus; ContaDegrau++)
            {
                //Simulação da subida de 10 degraus de uma
                //calçada portuguesa como uma criança.
                Console.WriteLine($"Levantar o pé esquerdo e pousar no degrau {ContaDegrau}.");
                Console.WriteLine($"Levantar o pé direito e pousar no degrau {ContaDegrau}.\n");
            }


        }//Fim da função Main.
    }// Fim da classe "C0704_Ex04SubirDezDegrausV4_Bruna"
}//Fim do namespace "UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo"
