using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao
{
    internal class _03_Sequencia_Bruna
    {
        // Função principal do programa
        static void Maint03(string[] args)
        {
            // 01. Dados
            int Numero = 7;

            // 02. Algoritmo
            // 02.01 Repete enquanto o número for menor ou igual a 23
            while (Numero <= 23)
            {
                // 03. Resultado
                // 03.01 Mostra o número atual
                Console.WriteLine(Numero);

                // 02.02 Soma 3 para passar ao próximo número
                Numero = Numero + 3;
            }

            Console.ReadLine();
        } // Fim da Main ().
    } // Fim da classe _03_Sequencia_Bruna.
} // Fim do namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao.
