//**********************************************************************************
// Estudo da instrução de ciclo ou repetição: do-while.
//**********************************************************************************
// Conteúdos: instrução de ciclo/repetição/iteração: do-while.
//**********************************************************************************
// Enunciado: Apresenta os números de 5 a 20 de 2 em 2.
//**********************************************************************************
// Operadores de atribuição ("assignment")
//
//      - Atribuição aditiva:           +=
//      - Atribuição subtrativa:        -=
//      - Atribuição multiplicativa:    *=
//      - Atribuição divisora:          /=
//      - Atribuição de módulo:         %=
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap07_EstruturasDeCiclo.exercicio_0703
{
    internal class UFCD_ALG_B_06_Bruna
    {
        // Função principal do programa.
        static void MainEx070305(string[] args)
        {
            // 01. Dados
            int conta = 0;              // Variável contadora do ciclo.

            // 02. Algoritmo
            Console.Clear();            // Limpa o ecrã da consola.
            Console.WriteLine("1.Apresenta os numeros de 5 a 20 de 2 em 2:\n");

            conta = 5;                  // Valor inicial da variável contadora.

            // Ciclo "do-while": executa primeiro e só depois testa a condição.
            do
            {
                Console.WriteLine("Numero: " + conta + ".\n");
                conta += 2;             // Variação: aumenta 2 a cada volta.
            } while (conta < 21);       // Atenção: leva ";" no fim.

            Console.Write("\n");

            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar ... ");
            Console.Read();             // -> espera uma letra

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".