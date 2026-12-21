//*****************************************************************
//* Conteúdos: "Array" de números inteiros em C/C++.
//*****************************************************************
//* Enunciado: Faça um programa que recebe sete valores de
//* caixas vendidas durante os vários dias da semana e apresenta os
//* valores inseridos, o total de vendas da semana e o valor
//* das vendas em euros.
//*****************************************************************
//* Entrada(s): sete valores das vendas, preço de uma caixa.
//* Saída(s): total de vendas e valor de vendas.
//*****************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_08._01_A
{
    internal class VetoresFT_Bruna
    {
        static void Mainex0804(string[] args)
        {
            // 1. Declaração e inicialização das variáveis
            int[] vendas = new int[7];      // "Array" de sete valores
            float custoCaixa = 0;
            int soma = 0;

            vendas[0] = 0; vendas[1] = 0; vendas[2] = 0; vendas[3] = 0; vendas[4] = 0;
            vendas[5] = 0; vendas[6] = 0;

            // 2. Obter as vendas para os dias da semana
            Console.Write("Quantas caixas vendeu na Segunda? ");
            vendas[0] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Terca?   ");
            vendas[1] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Quarta?  ");
            vendas[2] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Quinta?  ");
            vendas[3] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Sexta?   ");
            vendas[4] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Sabado?  ");
            vendas[5] = Convert.ToInt16(Console.ReadLine());

            Console.Write("Quantas caixas vendeu na Domingo? ");
            vendas[6] = Convert.ToInt16(Console.ReadLine());

            // 3. Apresenta valores lidos
            Console.Write("\n->Lista de Vendas \n");
            Console.Write("Vendas na Segunda: {0}.\n", vendas[0]);
            Console.Write("Vendas na   Terca: {0}.\n", vendas[1]);
            Console.Write("Vendas na  Quarta: {0}.\n", vendas[2]);
            Console.Write("Vendas na  Quinta: {0}.\n", vendas[3]);
            Console.Write("Vendas na   Sexta: {0}.\n", vendas[4]);
            Console.Write("Vendas no  Sabado: {0}.\n", vendas[5]);
            Console.Write("Vendas no Domingo: {0}.\n", vendas[6]);

            // 4. Apresenta o valor das vendas das caixas
            soma = vendas[0] + vendas[1] + vendas[2] + vendas[3] +
              vendas[4] + vendas[5] + vendas[6];
            Console.Write("\n Total de vendas: {0}.\n\n", soma);

            // 5. Pede o valor do custo de cada caixa
            Console.Write("Quanto custa cada caixa? ");
            custoCaixa = (float)Convert.ToDouble(Console.ReadLine());
            Console.Write("\n\n");

            // 6. Apresenta o total de vendas
            Console.Write("Valor total de vendas: {0,7:F2} euros!\n\n",
            custoCaixa * soma);
            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();      // -> espera uma letra
        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".