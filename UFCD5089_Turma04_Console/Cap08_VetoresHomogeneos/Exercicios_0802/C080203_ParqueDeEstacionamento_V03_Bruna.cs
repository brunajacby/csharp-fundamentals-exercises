//***************************************************************************
//* Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou "Arrays")
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que permite gerir a ocupação dos
//*     sete lugares de um parque de estacionamento.
//*     O programa deve apresentar o seguinte menu de opções:
//*     1. Listar lugares.
//*     2. Ocupar lugar.
//*     3. Libertar lugar.
//*     4. Sair do programa.
//*
//*     O programa deve dar a possibilidade ser repetido.
//*
//*  Versão 1.0 - Consideração das especificações em detrimento da
//*               robustez (validação dos dados de entrada).
//*
//*  Versão 2.0 - Validação das entradas
//*             - Validação pela negativa.
//*
//*  Versão 3.0 - Optimização da validação.
//*             - Cláusulas de Guarda.
//*
//***************************************************************************
//* Solução:
//* 01. Dados.
//*     01.01 Quais são os dados do programa?
//*     01.02 Como classificar os dados do programa?
//*
//* 01.01 Quais são os dados do programa?
//*       Análise de Entradas/Saídas - Modelo de Caixa Negra
//*
//*       Entrada(s):
//*           - escolha da opção do menu;
//*           - numLugar a ocupar ou a libertar
//*           - resposta - confirmação da saída
//*       Caixa Negra do Programa:
//*           - Representação do Parque
//*             "lugares" com 7 elementos inteiros (0 - LIVRE; 1 - OCUPADO)
//*           - Controlo da saída do programa:
//*             "queroSair" - booleana
//*       Saída(s):
//*           - Saída de cada opção:
//*             Opção 1 - Listagem do estado de cada lugar.
//*             Opção 2 - Mensagem de "feedback".
//*             Opção 3 - Mensagem de "feedback".
//*             Opção 4 - Mensagem de despedida.
//*
//* 01.02 Como classificar os dados do programa?
//*
//*       Entrada(s):
//*           - escolha da opção do menu; (char)
//*           - numLugar a ocupar ou a libertar (int)
//*           - resposta - confirmação da saída (char)
//*       Caixa Negra do Programa:
//*           - Representação do Parque
//*             "lugares" com 7 elementos inteiros (0 - LIVRE; 1 - OCUPADO)
//*           - Controlo da saída do programa:
//*             "queroSair" - booleana
//*       Saída(s):
//*           - Saída de cada opção:
//*             Opção 1 - Listagem do estado de cada lugar.
//*             Opção 2 - Mensagem de "feedback".
//*             Opção 3 - Mensagem de "feedback".
//*             Opção 4 - Mensagem de despedida.
//*
//***************************************************************************
//* 02 Algoritmo
//*
//* Ciclo principal do programa:
//*     02.00 Apresentação do menu de opções
//*     02.01 Obter a escolha do utilizador.
//*     02.02 Para a opção escolhida:
//*             - Obter as entradas da opção
//*             - Processar as entradas
//*             - Apresentar a(s) saída(s).
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_0801
{
    internal class C080203_ParqueDeEstacionamento_V03_Bruna
    {
        // Função Principal do Programa
        public static void Mainex080203(string[] args)
        {
            // 01. Dados
            // 01.01 Definição de constantes.
            const int NUMLUGARES = 7;
            const int LIVRE = 0, OCUPADO = 1;

            // 01.02 Declaração e Inicialização de variáveis.
            bool queroSair = false;
            char escolha = '\0';
            int[] lugares = new int[NUMLUGARES];

            // 02. Algoritmo
            // 02.01 Inicialização do vetor.
            for (int contaLugar = 0; contaLugar < NUMLUGARES; contaLugar++)
            {
                lugares[contaLugar] = LIVRE;
            }

            // 02.02 Ciclo Principal do Programa.
            do
            {
                // 02.02.01 Apresentar o menu.
                Console.Clear(); // Limpa o ecrã.
                Console.ForegroundColor = ConsoleColor.Green;
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine("*************************************");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*            Parque Gest            *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*     A. Listar lugares.            *");
                Console.WriteLine("*     B. Ocupar lugar.              *");
                Console.WriteLine("*     C. Libertar lugar.            *");
                Console.WriteLine("*     D. Sair do Programa.          *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*************************************");
                Console.WriteLine();  // Linha vazia.

                // 02.02.02 Obter a escolha do utilizador.
                Console.Write("Qual é a sua escolha (A-D) [A]? ");
                string respostaEsc = Console.ReadLine();
                Console.WriteLine();

                // Se a resposta for <ENTER>
                if (string.IsNullOrEmpty(respostaEsc))
                {
                    // Escolha predefinida
                    escolha = 'A';
                }
                else
                {
                    // escolha é o primeiro caractere da string.
                    escolha = respostaEsc[0];
                }

                // 02.02.03 Processamento da escolha.
                switch (escolha)
                {
                    case 'A':  // Listar Lugares.
                    case 'a':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Listagem de lugares");
                            for (int contaLugar = 0; contaLugar < NUMLUGARES;
                                contaLugar++)
                            {
                                Console.Write($" -> Lugar {contaLugar + 1}: ");
                                if (lugares[contaLugar] == LIVRE)
                                    Console.WriteLine("livre.");
                                else
                                    Console.WriteLine("ocupado.");
                            }
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'B':  // Ocupar lugar.
                    case 'b':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Marcação de um lugar:");
                            Console.Write("Qual é o lugar a ocupar (1-"
                                + NUMLUGARES + ")? ");
                            string entradaLugar = Console.ReadLine();
                            int numLugar = 0;

                            // Guarda 1: resposta vazia.
                            if (string.IsNullOrEmpty(entradaLugar))
                            {
                                Console.WriteLine("Não escolheu qualquer lugar!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 2: valor não numérico.
                            if (!int.TryParse(entradaLugar, out numLugar))
                            {
                                Console.WriteLine("Não inseriu valor numérico!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 3: valor fora da gama.
                            if (numLugar < 1 || numLugar > NUMLUGARES)
                            {
                                Console.WriteLine("Valor indicado fora da gama "
                                    + "permitida!");
                                Console.WriteLine("Os lugares válidos vão de 1 até "
                                    + NUMLUGARES + "!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 4: lugar já ocupado.
                            if (lugares[numLugar - 1] == OCUPADO)
                            {
                                Console.WriteLine("Lugar já está ocupado!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Valor válido: ocupar o lugar.
                            lugares[numLugar - 1] = OCUPADO;
                            Console.WriteLine("Lugar ocupado com sucesso!");
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'C':  // Libertar lugar.
                    case 'c':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Libertação de um lugar:");
                            Console.Write("Qual é o lugar a libertar (1-"
                                + NUMLUGARES + ")? ");
                            string entradaLugar = Console.ReadLine();
                            int numLugar = 0;

                            // Guarda 1: resposta vazia.
                            if (string.IsNullOrEmpty(entradaLugar))
                            {
                                Console.WriteLine("Não escolheu qualquer lugar!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 2: valor não numérico.
                            if (!int.TryParse(entradaLugar, out numLugar))
                            {
                                Console.WriteLine("Não inseriu valor numérico!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 3: valor fora da gama.
                            if (numLugar < 1 || numLugar > NUMLUGARES)
                            {
                                Console.WriteLine("Valor indicado fora da gama "
                                    + "permitida!");
                                Console.WriteLine("Os lugares válidos vão de 1 até "
                                    + NUMLUGARES + "!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Guarda 4: lugar já livre.
                            if (lugares[numLugar - 1] == LIVRE)
                            {
                                Console.WriteLine("Lugar já está livre!");
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                                break;
                            }

                            // Valor válido: libertar o lugar.
                            lugares[numLugar - 1] = LIVRE;
                            Console.WriteLine("Lugar libertado com sucesso!");
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'D':  // Sair do programa.
                    case 'd':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
                            string respostaS = Console.ReadLine();

                            // Guarda: carregou-se em ENTER (assume "N").
                            if (string.IsNullOrEmpty(respostaS))
                                break;

                            char resposta = respostaS[0];
                            if (resposta == 's' || resposta == 'S')
                                queroSair = true;
                            break;
                        }
                    default:   // Escolha inválida.
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Escolha inválida.");
                            Console.WriteLine("As escolhas vão de A a D.");
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                }   // Fim do "switch".

            } while (!queroSair); // while (queroSair == false);

            // 02.03 Despedida do programa.
            Console.WriteLine("Obrigado por usar o programa.");
            Console.WriteLine("Volte sempre!");

        } // Fim da função "Main()".

    } // Fim classe da "C080203_ParqueDeEstacionamento_V03_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos.Exercicios_0801".