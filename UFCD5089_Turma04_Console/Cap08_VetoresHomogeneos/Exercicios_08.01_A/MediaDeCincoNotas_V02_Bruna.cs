//*********************************************************************************************
//* Média de cinco notas - versão II
//*********************************************************************************************
//* Problema: Ler cinco notas, mostrá-las no ecrã e calcular a sua média.
//*
//* Solução: Em vez de cinco variáveis separadas, usar um "array" (vetor)
//*          de cinco inteiros (notas[0] a notas[4]) e uma variável real
//*          (media). Ler as notas para o array, mostrá-las e calcular a
//*          média, somando as cinco posições e dividindo por 5.
//*
//* Algoritmo:
//*   1. Início
//*   2. Declarar notas[5] (array de inteiros) e media (real)
//*   3. Inicializar notas[0] a notas[4] com 0
//*   4. Ler notas[0], notas[1], notas[2], notas[3], notas[4]
//*   5. Escrever notas[0], notas[1], notas[2], notas[3], notas[4]
//*   6. media <- (notas[0] + notas[1] + notas[2] + notas[3] + notas[4]) / 5
//*   7. Escrever media
//*   8. Esperar que o utilizador prima uma tecla
//*   9. Fim
//*
//* Entrada: notas[0], notas[1], notas[2], notas[3], notas[4] (números inteiros)
//*          Exemplo: 12, 8, 16, 17, 14
//*
//* Saída:   As cinco notas lidas e a média (número real)
//*          Exemplo: Nota1: 12. Nota2: 8. Nota3: 16. Nota4: 17. Nota5: 14.
//*                   -> Media: 13,4.
//********************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_08._01_A
{
    internal class MediaDeCincoNotas_V02_Bruna
    {
        static void Mainex0802(string[] args)
        {
            // 1. Declaração e inicialização de variáveis
            int[] notas = new int[5];
            // Declaração de um "array" com cinco variáveis inteiras.
            float media = 0;

            // Inicialização do "array"
            notas[0] = 0; notas[1] = 0; notas[2] = 0; notas[3] = 0; notas[4] = 0;
            // Cada uma das variáveis tem o nome do agrupamento e um índice
            // Os índices em C/C++/C# começam em 0.

            // Lê as cinco notas
            Console.Clear();
            Console.WriteLine("Leitura das notas: \n");
            Console.WriteLine("Insira a nota1: ");
            notas[0] = Convert.ToInt16(Console.ReadLine()); // Lê a 1.ª nota.
            Console.WriteLine("Insira a nota2: ");
            notas[1] = Convert.ToInt16(Console.ReadLine()); // Lê a 2.ª nota.
            Console.WriteLine("Insira a nota3: ");
            notas[2] = Convert.ToInt16(Console.ReadLine()); // Lê a 3.ª nota.
            Console.WriteLine("Insira a nota4: ");
            notas[3] = Convert.ToInt16(Console.ReadLine()); // Lê a 4.ª nota.
            Console.WriteLine("Insira a nota5: ");
            notas[4] = Convert.ToInt16(Console.ReadLine()); // Lê a 5.ª nota.

            // Mostra as cinco notas
            Console.WriteLine("\nNotas Lidas: \n");
            Console.WriteLine("Nota1: " + notas[0] + ".\n"); // Mostra a 1.ª nota.
            Console.WriteLine("Nota2: " + notas[1] + ".\n"); // Mostra a 2.ª nota.
            Console.WriteLine("Nota3: " + notas[2] + ".\n"); // Mostra a 3.ª nota.
            Console.WriteLine("Nota4: " + notas[3] + ".\n"); // Mostra a 4.ª nota.
            Console.WriteLine("Nota5: " + notas[4] + ".\n"); // Mostra a 5.ª no

            media = (float)(notas[0] + notas[1] + notas[2] + notas[3] + notas[4]) / 5;
            Console.WriteLine("\n-> Media: " + media + ".\n");

            Console.Write("\n"); Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();      // -> espera uma letra
        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".
