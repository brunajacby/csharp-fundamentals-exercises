//***************************************************************************
//* Capítulo 09 - Estruturas de Dados Heterogéneas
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
//*  Versão 4.0 - Acrescentar a matrícula do veículo.
//*
//*  Versão 5.0 - Acrescentar a data e hora de entrada do veículo
//*               no parque.
//*
//*  Versão 6.0 - Transformar os vetores de atributos em um único
//*               vetor de uma estrutura de dados que caracteriza cada
//*               lugar do parque de estacionamento.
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
//*           - matrícula do veículo
//*           - resposta - confirmação da saída
//*       Caixa Negra do Programa:
//*           - Representação do Parque
//*             "lugares" com 7 elementos inteiros (0 - LIVRE; 1 - OCUPADO)
//*             "matriculas" com 7 elementos string
//*             "datasEntrada" com 7 elementos string
//*             "horasEntrada" com 7 elementos string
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
//*           - matrícula do veículo (string)
//*           - resposta - confirmação da saída (char)
//*       Caixa Negra do Programa:
//*           - Representação do Parque
//*             "lugares" com 7 elementos inteiros (0 - LIVRE; 1 - OCUPADO)
//*             "matriculas" com 7 elementos string
//*             "datasEntrada" com 7 elementos string (dd/MM/yyyy)
//*             "horasEntrada" com 7 elementos string (HH:mm)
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

namespace UFCD5089_Turma04_Console.Cap09_EstruturasHeterogeneas
{
    // Definição da Estrutura de Dados que caracteriza cada lugar do parque de estacionamento.
    struct Lugar
    {
        public int Estado;                  // Atributos ou campos.
        public string Matricula;  
        public string DataEntrada;  
        public string HoraEntrada; 
    }


    internal class C090101_Ex01_ParqueDeEstacionamento_V06_Bruna
    {
        // Função Principal do Programa
        public static void MainC090101(string[] args)
        {
            // 01. Dados
            // 01.01 Definição de constantes.
            const int NUMLUGARES = 7;
            const int LIVRE = 0, OCUPADO = 1;

            // 01.02 Declaração e Inicialização de variáveis.
            bool queroSair = false;
            char escolha = '\0';

            // Declaração de um vetor de "struct" Lugar.
            Lugar[] lugares = new Lugar[NUMLUGARES];  // Vetor de estruturas que representa os lugares do parque de estacionamento.

            // 02. Algoritmo
            // 02.01 Inicialização dos vetores.
            for (int contaLugar = 0; contaLugar < NUMLUGARES; contaLugar++)
            {
                lugares[contaLugar].Estado = LIVRE;
                lugares[contaLugar].Matricula = "";
                lugares[contaLugar].DataEntrada = "";
                lugares[contaLugar].HoraEntrada = "";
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
                                if (lugares[contaLugar].Estado == LIVRE)
                                    Console.WriteLine("livre.");
                                else
                                    Console.WriteLine("ocupado -> "
                                        + lugares[contaLugar].Matricula
                                        + " (Data: " + lugares[contaLugar].DataEntrada
                                        + " Hora: " + lugares[contaLugar].HoraEntrada + ").");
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
                            // Verificar de a resposta está vazia.
                            if (string.IsNullOrEmpty(entradaLugar))
                            {
                                Console.WriteLine("Não escolheu qualquer lugar!");
                            }
                            else if (!int.TryParse(entradaLugar, out numLugar))
                            {
                                Console.WriteLine("Não inseriu valor numérico!");
                            }
                            else // Valor numérico
                            {
                                if (numLugar < 1 || numLugar > NUMLUGARES)
                                {
                                    Console.WriteLine("Valor indicado fora da gama "
                                        + "permitida!");
                                    Console.WriteLine("Os lugares válidos vão de 1 até "
                                        + NUMLUGARES + "!");
                                }
                                else // Valor de lugar válido.
                                {
                                    if (lugares[numLugar - 1].Estado == OCUPADO)
                                    {
                                        Console.WriteLine("Lugar já está ocupado!");
                                    }
                                    else
                                    {
                                        Console.Write("Qual é a matrícula do veículo? ");
                                        lugares[numLugar - 1].Matricula = Console.ReadLine();

                                        // Registar a data e hora de entrada (do sistema).
                                        DateTime agora = DateTime.Now;
                                        lugares[numLugar - 1].DataEntrada = agora.ToString("dd/MM/yyyy");
                                        lugares[numLugar - 1].HoraEntrada = agora.ToString("HH:mm:ss");

                                        lugares[numLugar - 1].Estado = OCUPADO;
                                        Console.WriteLine("Lugar ocupado com sucesso!");
                                        
                                    }
                                }
                            }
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
                            // Verificar de a resposta está vazia.
                            if (string.IsNullOrEmpty(entradaLugar))
                            {
                                Console.WriteLine("Não escolheu qualquer lugar!");
                            }
                            else if (!int.TryParse(entradaLugar, out numLugar))
                            {
                                Console.WriteLine("Não inseriu valor numérico!");
                            }
                            else // Valor numérico
                            {
                                if (numLugar < 1 || numLugar > NUMLUGARES)
                                {
                                    Console.WriteLine("Valor indicado fora da gama "
                                        + "permitida!");
                                    Console.WriteLine("Os lugares válidos vão de 1 até "
                                        + NUMLUGARES + "!");
                                }
                                else // Valor de lugar válido.
                                {
                                    if (lugares[numLugar - 1].Estado == LIVRE)
                                    {
                                        Console.WriteLine("Lugar já está livre!");
                                    }
                                    else
                                    {
                                        lugares[numLugar - 1].Estado = LIVRE;
                                        lugares[numLugar - 1].Matricula = "";
                                        lugares[numLugar - 1].DataEntrada = "";
                                        lugares[numLugar - 1].HoraEntrada = "";
                                        Console.WriteLine("Lugar libertado com sucesso!");
                                    }
                                }
                            }
                            Console.WriteLine();
                            Console.Write("Prima em <ENTER> para continuar ... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'd':
                    case 'D':  // Sair do programa.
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

    } // Fim classe da "C090101_Ex01_ParqueDeEstacionamento_V06_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap09_EstruturasHeterogeneas".