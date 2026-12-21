//*****************************************************************
//* Média de notas
//*****************************************************************
//* Enunciado: Faça um programa que recebe um número qualquer de
//* notas e apresenta sua média com três casas decimais.
//*****************************************************************
//* Entrada(s): número de notas (inteiro), notas (real).
//* Saída(s): média de notas (real).
//*****************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_08._01_A
{
    internal class VetoresFT_MediaDeNotas_Bruna
    {
        static void Mainex0805(string[] args)
        {
            // 1. Obtenção do número de notas a ler
            int numNotas = 0;
            Console.Clear();
            Console.WriteLine("Leitura das notas: \n");
            Console.Write("Quantas notas vai inserir? ");
            numNotas = Convert.ToInt16(Console.ReadLine());

            int[] notas = new int[numNotas];
            // Declaração de um "array" de variáveis inteiras.
            float media = 0; int contaNota = 0;

            // Inicialização do "array"
            for (contaNota = 0; contaNota < numNotas; contaNota++)
                notas[contaNota] = 0;

            // Lê as cinco notas
            Console.Clear();
            for (contaNota = 0; contaNota < numNotas; contaNota++)
            {
                Console.WriteLine("Insira a nota" + contaNota + 1 + ": ");
                notas[contaNota] = Convert.ToInt16(Console.ReadLine());
            }

            // Mostra as cinco notas
            Console.WriteLine("\nNotas Lidas: \n");

            for (contaNota = 0; contaNota < numNotas; contaNota++)
                Console.WriteLine("Nota" + (contaNota + 1) + ": " + notas[contaNota] + ".\n");

            // Cálculo da média
            media = 0;
            for (contaNota = 0; contaNota < numNotas; contaNota++)
                media = media + (float)(notas[contaNota]) / numNotas;
            Console.WriteLine("\n-> Media: {0, 7:F3}.\n ", media);

            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();      // -> espera uma letra
        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".