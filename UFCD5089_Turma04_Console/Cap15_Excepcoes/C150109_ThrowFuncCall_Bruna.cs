//*****************************************************************************
// Capítulo 15 - Exceções
//*****************************************************************************
// Exemplo de lançamento de uma exceção de uma função para outra.
//
//*****************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap15_Excepcoes
{
    internal class C150109_ThrowFuncCall_Bruna
    {
        //**************************************
        // Função principal do programa
        //**************************************
        public static void MainC150109(string[] args)
        {
            try
            {
                mostrarSaldo(123);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erro no 'Main': {e.Message}");
            }

        } // Fim da função Main().

        //**************************************
        // Função mostrarSaldo
        //**************************************

        static void mostrarSaldo(int idConta)
        {
            Console.WriteLine("A consultar o saldo...");
            decimal saldo = obterSaldo(idConta);
            Console.WriteLine($"Saldo: {saldo:C}.");

        } // Fim da função mostrarSaldo().

        //**************************************
        // Função obterSaldo
        //**************************************

        static decimal obterSaldo(int idConta)
        {
            // Simulação de uma situação em que não encontra a conta
            if (idConta != 124)
            {
                throw new Exception("A conta não foi encontrada.");
            }

            // Simulação da situação em que a conta foi encontrada
            return 1550.50m;

        } // Fim da função obterSaldo().

    } //Fim da classe "C150109_ThrowFuncCall_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".