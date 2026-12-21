using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao
{
    internal class C060109_ValidaOuNao_V4_Bruna
    {
        // Função principal do programa.
        public static void MainC060109(string[] args)
        {
            // 01. Dados
            float NotaFinal = 0.0f;     // Nota final introduzida pelo utilizador.
            string mensagem = "";       // Resultado da validação.

            // 02. Algoritmo
            // 02.01 Obter a nota final do utilizador.
            Console.Write("Digite a Nota Final (use vírgula como separador decimal): ");
            NotaFinal = (float)Convert.ToDouble(Console.ReadLine());

            // 02.02 Determinar a mensagem com o operador ternário.
            //       (condição) ? valor_se_verdadeiro : valor_se_falso
            mensagem = (NotaFinal >= 9.5f) ? "VALIDADO!" : "NAO VALIDADO!";

            // 02.03 Apresentar a nota final e a mensagem.
            Console.WriteLine("Nota Final: " + NotaFinal.ToString("0.00") + " - " + mensagem);

        } // Fim da função principal do programa.

    } // Fim da classe "C060109_Validacao_V01_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicios06".