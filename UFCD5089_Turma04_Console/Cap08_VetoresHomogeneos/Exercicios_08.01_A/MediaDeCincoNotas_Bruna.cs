//************************************************************
//* Média de cinco notas - versão 1
//************************************************************
//************************************************************
//* Problema: Ler cinco notas, mostrá-las no ecrã e calcular a sua média.
//*
//* Solução: Criar cinco variáveis inteiras (nota1 a nota5), uma para cada
//*          nota, e uma variável real (media). Ler as notas, mostrá-las e
//*          calcular a média, somando as cinco notas e dividindo por 5.
//*
//* Algoritmo:
//*   1. Início
//*   2. Declarar nota1, nota2, nota3, nota4, nota5 (inteiros) e media (real)
//*   3. Ler nota1, nota2, nota3, nota4, nota5
//*   4. Escrever nota1, nota2, nota3, nota4, nota5
//*   5. media <- (nota1 + nota2 + nota3 + nota4 + nota5) / 5
//*   6. Escrever media
//*   7. Esperar que o utilizador prima uma tecla
//*   8. Fim
//*
//* Entrada: nota1, nota2, nota3, nota4, nota5 (números inteiros)
//*          
//*
//* Saída:   As cinco notas lidas e a média (número real)
//*         
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_08._01_A
{
    internal class MediaDeCincoNotas_Bruna
    {
        static void Mainex0801(string[] args)
        {
            // 1. Declaração e inicialização de variáveis
            int nota1 = 0, nota2 = 0, nota3 = 0, nota4 = 0, nota5 = 0;
            float media = 0;

            // Lê as cinco notas
            Console.Clear();
            Console.WriteLine("Leitura das notas: \n");
            Console.WriteLine("Insira a nota1: ");
            nota1 = Convert.ToInt16(Console.ReadLine()); // Lê a 1.ª nota.
            Console.WriteLine("Insira a nota2: ");
            nota2 = Convert.ToInt16(Console.ReadLine()); // Lê a 2.ª nota.
            Console.WriteLine("Insira a nota3: ");
            nota3 = Convert.ToInt16(Console.ReadLine()); // Lê a 3.ª nota.
            Console.WriteLine("Insira a nota4: ");
            nota4 = Convert.ToInt16(Console.ReadLine()); // Lê a 4.ª nota.
            Console.WriteLine("Insira a nota5: ");
            nota5 = Convert.ToInt16(Console.ReadLine()); // Lê a 5.ª nota.

            // Mostra as cinco notas
            Console.WriteLine("\nNotas Lidas: \n");
            Console.WriteLine("Nota1: " + nota1 + ".\n"); // Mostra a 1.ª nota.
            Console.WriteLine("Nota2: " + nota2 + ".\n"); // Mostra a 2.ª nota.
            Console.WriteLine("Nota3: " + nota3 + ".\n"); // Mostra a 3.ª nota.
            Console.WriteLine("Nota4: " + nota4 + ".\n"); // Mostra a 4.ª nota.
            Console.WriteLine("Nota5: " + nota5 + ".\n"); // Mostra a 5.ª nota..

            media = (float)(nota1 + nota2 + nota3 + nota4 + nota5) / 5;
            Console.WriteLine("\n-> Media: " + media + ".\n");
            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();      // -> espera uma letra
        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace". 