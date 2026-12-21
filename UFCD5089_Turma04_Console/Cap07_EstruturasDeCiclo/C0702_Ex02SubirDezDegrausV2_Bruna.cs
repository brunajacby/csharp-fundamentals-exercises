//******************************************************************************
// Capítulo 07 - Estruturas de Ciclo, ou de Repetição ou de Iteração
//******************************************************************************
// Enunciado do Problema:
//
//      Faça um programa que permite simular a subida de 10
//      degraus de uma calçada portuguesa como uma criança.
//
//      Versão 01 - Sem utilização de qualquer instrução de ciclo.
//
//
//      Versão 02 - Com utilização de um instrução de ciclo "for", mas 
//                  com uma solução incorreta, pois mantém-se no primeiro
//                  degrau.
//
//******************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo
{
    internal class C0702_Ex02SubirDezDegrausV2_Bruna
    {
        // Função principal do programa.
        public static void MainC0702(string[] args)
        {
            // Declaração e inicialização da variável contadora de degraus.
            int ContaDegrau = 1;

            // Solução incorreta - mantém - se no primeiro degrau.
            for(ContaDegrau = 1; ContaDegrau < 11; ContaDegrau++)
            {
                //Simulação da subida de 10 degraus de uma
                //calçada portuguesa como uma criança.
                Console.WriteLine("Levantar o pé esquerdo e pousar no degrau 1.");
                Console.WriteLine("Levantar o pé direito e pousar no degrau 1.\n");
            }
        }//Fim da função do programa.
    }// Fim da classe "C0702_Ex02SubirDezDegrausV2_Bruna"
}//Fim do namespace "UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo"
