//**************************************************************************************
//* Média de cinco notas - versão III
//**************************************************************************************
//* Problema: Ler cinco notas, mostrá-las no ecrã e calcular a sua média.
//*
//* Solução: Usar uma constante (NUMNOTAS = 5), um "array" de inteiros
//*          (notas) com NUMNOTAS posições, uma variável real (media) e um
//*          contador (contaNota). Usar ciclos "for" para inicializar, ler
//*          e mostrar as notas e também para calcular a média.
//*
//* Algoritmo:
//*   1. Início
//*   2. Declarar NUMNOTAS <- 5 (constante), notas[NUMNOTAS] (array de
//*      inteiros), media (real) e contaNota (inteiro)
//*   3. Para contaNota de 0 até NUMNOTAS-1 fazer
//*        notas[contaNota] <- 0
//*   4. Para contaNota de 0 até NUMNOTAS-1 fazer
//*        Escrever "Insira a nota", contaNota+1
//*        Ler notas[contaNota]
//*   5. Para contaNota de 0 até NUMNOTAS-1 fazer
//*        Escrever "Nota", contaNota+1, notas[contaNota]
//*   6. media <- 0
//*   7. Para contaNota de 0 até NUMNOTAS-1 fazer
//*        media <- media + notas[contaNota] / NUMNOTAS
//*   8. Escrever media
//*   9. Esperar que o utilizador prima uma tecla
//*  10. Fim
//*
//* Entrada: notas[0] a notas[4] (números inteiros)
//*          Exemplo: 12, 8, 16, 17, 14
//*
//* Saída:   As cinco notas lidas e a média (número real)
//*          Exemplo: Nota1: 12. Nota2: 8. Nota3: 16. Nota4: 17. Nota5: 14.
//*                   -> Media: 13,4.
//***************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_08._01_A
{
    internal class MediaDeCincoNotas_V03_Bruna
    {
        static void Mainex0803(string[] args)
        {
            // 1. Declaração e inicialização de variáveis
            const int NUMNOTAS = 5;
            int[] notas = new int[NUMNOTAS]; // Declaração de um "array" com cinco variáveis inteiras.
            float media = 0;
            int contaNota = 0;

            // Inicialização do "array"
            for (contaNota = 0; contaNota < NUMNOTAS; contaNota++)
            {
                notas[contaNota] = 0;
            }

            // Lê as cinco notas
            Console.Clear();
            Console.WriteLine("Leitura das notas: \n");
            for (contaNota = 0; contaNota < NUMNOTAS; contaNota++)
            {
                Console.WriteLine("Insira a nota" + (contaNota + 1) + ": ");
                notas[contaNota] = Convert.ToInt16(Console.ReadLine());
            }

            // Mostra as cinco notas
            Console.WriteLine("\nNotas Lidas: \n");
            for (contaNota = 0; contaNota < NUMNOTAS; contaNota++)
            {
                Console.WriteLine("Nota" + (contaNota + 1) + ": " + notas[contaNota] + ".\n");
            }

            // Cálculo da média
            media = 0;
            for (contaNota = 0; contaNota < NUMNOTAS; contaNota++)
            {
                media = media + (float)(notas[contaNota]) / NUMNOTAS;
            }

            Console.WriteLine("\n-> Media: " + media + ".\n");
            Console.Write("\n");
            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read(); // -> espera uma letra
        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".