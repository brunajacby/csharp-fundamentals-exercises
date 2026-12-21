//***************************************************************************
//* Capítulo 08 - Estruturas de Dados Homogéneas (Vetores ou "Arrays")
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que gere a ocupação dos quartos de
//*     uma pensão com:
//*     - Três andares;
//*     - Sete quartos por andar.
//*
//*     O programa deve apresentar um menu com as seguintes opções:
//*     A. Listar quartos.
//*     B. Reservar quarto.
//*     C. Check-in.
//*     D. Check-out.
//*     E. Sair do programa.
//*
//*     Cada quarto tem os seguintes estados:
//*     - Livre (L);
//*     - Reservado (R);
//*     - Ocupado (O).
//*
//*     O programa deve dar a possibilidade de ser repetido.
//*
//***************************************************************************
//* Solução:
//* 01. Dados:
//*     01.01 Quais são os dados do programa?
//*     01.02 Como classificar esses dados?
//*
//* 01.01 Quais são os dados do programa?
//*       Análise de Entradas/Saídas - Modelo de Caixa Negra.
//*
//*       Entradas:
//*         - "escolha" - escolha do utilizador;
//*         - "numAndar"
//*         - "numQuarto"
//*         - "resposta" - confirmação
//*       Caixa Negra:
//*         - "quartos[,]" - representação digital da pensão
//*           com a dimensão 3 x 7 = 21 quartos.
//*         - "queroSair" - booleano que controla o fim do ciclo principal
//*           do programa.
//*       Saídas:
//*         - Opção A: listagem do quartos.
//*         - Opção B, C, D - mensagens de "feedback".
//*         - Opção E - despedida
//*         - Escolha inválida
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

namespace UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos
{
    internal class C0800206_Ex01_Pensao_V01_Bruna
    {
        // Função principal do programa
        public static void Mainex080206(string[] args)
        {

            // 01. Dados
            const int NUMANDARES = 3, NUMQUARTOSPORANDAR = 7;
            const char LIVRE = 'L', RESERVADO = 'R', OCUPADO = 'O';

            char escolha = '\0';
            bool queroSair = false;

            char[,] quartos = new char[NUMANDARES, NUMQUARTOSPORANDAR];

            // 02. Algoritmo
            // 02.01 Inicialização do(s) vetor(es)
            for (int cAndar = 0; cAndar < NUMANDARES; cAndar++)
            {
                for (int cQuarto = 0; cQuarto < NUMQUARTOSPORANDAR; cQuarto++)
                {
                    quartos[cAndar, cQuarto] = LIVRE;
                }
            }

            // 02.02 Ciclo principal do Programa
            do
            {
                // 02.02.01 Apresentar o menu.
                Console.Clear(); // Limpa o ecrã.
                Console.ForegroundColor = ConsoleColor.Green;
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine("*************************************");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*            Pensão Gest            *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*     A. Listar quartos.            *");
                Console.WriteLine("*     B. Reservar quarto.           *");
                Console.WriteLine("*     C. Check-in.                  *");
                Console.WriteLine("*     D. Check-out.                 *");
                Console.WriteLine("*     E. Sair do programa.          *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*************************************");
                Console.WriteLine();  // Linha vazia.

                // 02.02.02 Obter a escolha do utilizador.
                Console.Write("Qual é a sua escolha (A-E)? ");
                escolha = Convert.ToChar(Console.ReadLine());
                Console.WriteLine();

                // 02.02.03 Processamento da escolha.
                switch (escolha)
                {
                    case 'a':  // Listar quartos.
                    case 'A':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Listagem dos quartos:");
                            for (int cAndar = 0; cAndar < NUMANDARES; cAndar++)
                            {
                                Console.WriteLine($"- Andar {cAndar + 1}: ");
                                for (int cQuarto = 0; cQuarto < NUMQUARTOSPORANDAR; cQuarto++)
                                {
                                    Console.Write($"   -> Quarto {cAndar + 1}.0{cQuarto + 1}: ");
                                    if (quartos[cAndar, cQuarto] == LIVRE)
                                        Console.WriteLine("livre.");
                                    else if (quartos[cAndar, cQuarto] == RESERVADO)
                                        Console.WriteLine("reservado.");
                                    else
                                        Console.WriteLine("ocupado.");
                                } // Fim do ciclo "for" dos quartos num andar.
                                Console.WriteLine();
                                Console.Write("Prima em <ENTER> para continuar ... ");
                                Console.ReadLine();
                            } // Fim do ciclo "for" dos andares.
                            break;
                        }
                    case 'b':  // Reservar quarto.
                    case 'B':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Reserva de um quarto:");
                            Console.Write("Qual é o andar (1-" + NUMANDARES + ")? ");
                            int numAndar = Convert.ToInt16(Console.ReadLine());
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            int numQuarto = Convert.ToInt16(Console.ReadLine());

                            if (quartos[numAndar - 1, numQuarto - 1] != LIVRE)
                            {
                                Console.WriteLine("O quarto não está livre!");
                            }
                            else
                            {
                                quartos[numAndar - 1, numQuarto - 1] = RESERVADO;
                                Console.WriteLine("Quarto reservado com sucesso!");
                            }
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'c':  // Check-in.
                    case 'C':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Check-in de um quarto:");
                            Console.Write("Qual é o andar (1-" + NUMANDARES + ")? ");
                            int numAndar = Convert.ToInt16(Console.ReadLine());
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            int numQuarto = Convert.ToInt16(Console.ReadLine());

                            if (quartos[numAndar - 1, numQuarto - 1] == OCUPADO)
                            {
                                Console.WriteLine("O quarto já está ocupado!");
                            }
                            else
                            {
                                quartos[numAndar - 1, numQuarto - 1] = OCUPADO;
                                Console.WriteLine("Check-in efetuado com sucesso!");
                            }
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'd':  // Check-out.
                    case 'D':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Check-out de um quarto:");
                            Console.Write("Qual é o andar (1-" + NUMANDARES + ")? ");
                            int numAndar = Convert.ToInt16(Console.ReadLine());
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            int numQuarto = Convert.ToInt16(Console.ReadLine());

                            if (quartos[numAndar - 1, numQuarto - 1] != OCUPADO)
                            {
                                Console.WriteLine("O quarto não está ocupado!");
                            }
                            else
                            {
                                quartos[numAndar - 1, numQuarto - 1] = LIVRE;
                                Console.WriteLine("Quarto libertado com sucesso!");
                            }
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'e':
                    case 'E':  // Sair do programa.
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
                            char resposta = '\0';
                            string respostaS = Console.ReadLine();
                            // Carregou-se em ENTER.
                            if (string.IsNullOrEmpty(respostaS))
                                resposta = 'N';
                            else
                            {
                                resposta = respostaS[0];
                            }

                            if (resposta == 's' || resposta == 'S')
                                queroSair = true;
                            break;
                        }
                    default:   // Escolha inválida.
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Escolha inválida.");
                            Console.WriteLine("As escolhas vão de A a E.");
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                }   // Fim do "switch".

            } while (!queroSair);

            // 02.03 Despedida do programa.
            Console.WriteLine("Obrigado por usar o programa.");
            Console.WriteLine("Volte sempre!");

        } // Fim da função "Main()".

    } // Fim da classe "C080206_Ex01_Pensao_V01_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap08_VetoresHomogeneos".