using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao
{
    internal class _04_Estatistica_Bruna
    {
        // 01. Dados
        const int NUMVALORES = 8;

        // Função principal do programa
        public static void Maint04(string[] args)
        {
            // 01. Dados
            double[] numeros = new double[NUMVALORES];
            char escolha = '\0';
            char resposta = '\0';
            bool queroSair = false;

            // 02. Algoritmo

            // 02.01 Obter os 8 números
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Insira os {NUMVALORES} números:");

            // Guardar os 8 números no vetor
            for (int contaGaveta = 0; contaGaveta < numeros.Length; contaGaveta++)
            {
                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                numeros[contaGaveta] = Convert.ToDouble(Console.ReadLine());
            }

            // Ciclo principal do programa
            do
            {
                // 02.02 Apresentar o menu
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("*************************************");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*     A. Calcular a média.          *");
                Console.WriteLine("*     B. Calcular o máximo.         *");
                Console.WriteLine("*     C. Calcular o mínimo.         *");
                Console.WriteLine("*     D. Inserir novos números.     *");
                Console.WriteLine("*     E. Sair do programa.          *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*************************************");
                Console.WriteLine();

                // Mostrar os números atuais
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Números atuais:");

                for (int contaGaveta = 0; contaGaveta < numeros.Length; contaGaveta++)
                {
                    Console.Write($" {numeros[contaGaveta]}");
                }

                Console.WriteLine();
                Console.WriteLine();

                // 02.03 Obter a escolha do utilizador
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Qual é a sua escolha (A-E)? ");

                string escolhaS = Console.ReadLine();

                if (string.IsNullOrEmpty(escolhaS))
                    escolha = '\0';
                else
                    escolha = escolhaS[0];

                Console.WriteLine();

                // 02.04 Processamento da escolha
                switch (escolha)
                {
                    // Calcular a média
                    case 'a':
                    case 'A':
                        {
                            double soma = 0.0;

                            // Somar os 8 valores
                            for (int contaGaveta = 0; contaGaveta < numeros.Length; contaGaveta++)
                            {
                                soma = soma + numeros[contaGaveta];
                            }

                            // Calcular a média
                            double media = soma / numeros.Length;

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"A média dos valores é: {media:F2}");

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();

                            break;
                        }

                    // Calcular o máximo
                    case 'b':
                    case 'B':
                        {
                            double maximo = numeros[0];

                            // Procurar o maior valor
                            for (int contaGaveta = 1; contaGaveta < numeros.Length; contaGaveta++)
                            {
                                if (numeros[contaGaveta] > maximo)
                                    maximo = numeros[contaGaveta];
                            }

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"O máximo dos valores é: {maximo}");

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();

                            break;
                        }

                    // Calcular o mínimo
                    case 'c':
                    case 'C':
                        {
                            double minimo = numeros[0];

                            // Procurar o menor valor
                            for (int contaGaveta = 1; contaGaveta < numeros.Length; contaGaveta++)
                            {
                                if (numeros[contaGaveta] < minimo)
                                    minimo = numeros[contaGaveta];
                            }

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"O mínimo dos valores é: {minimo}");

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();

                            break;
                        }

                    // Inserir novos números
                    case 'd':
                    case 'D':
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"Insira os {NUMVALORES} novos números:");

                            // Substituir os valores antigos pelos novos
                            for (int contaGaveta = 0; contaGaveta < numeros.Length; contaGaveta++)
                            {
                                Console.Write($"Insira o valor {contaGaveta + 1}: ");
                                numeros[contaGaveta] = Convert.ToDouble(Console.ReadLine());
                            }

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Números atualizados com sucesso!");

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();

                            break;
                        }

                    // Sair do programa
                    case 'e':
                    case 'E':
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");

                            string respostaS = Console.ReadLine();

                            if (string.IsNullOrEmpty(respostaS))
                                resposta = 'N';
                            else
                                resposta = respostaS[0];

                            if (resposta == 's' || resposta == 'S')
                                queroSair = true;

                            break;
                        }

                    // Escolha inválida
                    default:
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Escolha inválida.");
                            Console.WriteLine("As escolhas vão de A a E.");

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();

                            break;
                        }
                }

            } while (!queroSair);

            // 02.05 Despedida do programa
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Obrigado por usar o programa.");
            Console.WriteLine("Volte sempre!");

            Console.ResetColor();
        }
    }
}