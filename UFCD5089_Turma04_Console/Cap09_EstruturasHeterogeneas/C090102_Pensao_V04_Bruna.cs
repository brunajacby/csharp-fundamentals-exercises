//***************************************************************************
//* Capítulo 09 - Estruturas de Dados Heterogéneas (Structs)
//***************************************************************************
//* Enunciado do Problema:
//*
//*     Faça um programa em C# que gere a ocupação dos estadoQuartos de
//*     uma pensão com:
//*     - Três andares;
//*     - Sete estadoQuartos por andar.
//*
//*     O programa deve apresentar um menu com as seguintes opções:
//*     A. Listar estadoQuartos.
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
//*     Versão 01: Consideração das especificações com reduzida
//*                 validação de entradas.
//*
//*     Versão 02: Efetuar a validação pela negativa dos dados de entrada.
//*
//*     Versão 03: Acrescentar os seguintes atributos para cada
//*                 quarto alugado.
//*                 - Nome do hóspede.
//*                 - Identificação do hóspede.
//*                 - Data de entrada.
//*
//*     Versão 04: Transformar os vetores de atributos num único vetor
//*                 de uma estrutura de dados que representa cada quarto
//*                 da pensão.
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
//*         - "estadoQuartos[,]" - representação digital da pensão
//*           com a dimensão 3 x 7 = 21 estadoQuartos.
//*         - "queroSair" - booleano que controla o fim do ciclo principal
//*           do programa.
//*       Saídas:
//*         - Opção A: listagem do estadoQuartos.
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

namespace UFCD5089_Turma04_Console.Cap09_EstruturasHeterogeneas
{
    //Definição da estrutura de dados que contém as características
    // de um quarto da pensão.
   struct Quarto
    {
        public char Estado;         // campo ou atributo.
        public string NomeHospede;
        public string IDHospede;
        public string DataCheckIn;


    }

    internal class C090102_Ex02_Pensao_V04_Bruna
    {
        // Função principal do programa
        public static void MainC090102(string[] args)
        {

            // 01. Dados
            const int NUMANDARES = 3, NUMQUARTOSPORANDAR = 7;
            const char LIVRE = 'L', RESERVADO = 'R', OCUPADO = 'O';

            char escolha = '\0';
            bool queroSair = false;

            Quarto[,] quartos = new Quarto[NUMANDARES, NUMQUARTOSPORANDAR];

            // 02. Algoritmo
            // 02.01 Inicialização do(s) vetor(es)
            for (int cAndar = 0; cAndar < NUMANDARES; cAndar++)
            {
                for (int cQuarto = 0; cQuarto < NUMQUARTOSPORANDAR; cQuarto++)
                {
                    quartos[cAndar, cQuarto].Estado = LIVRE;
                    quartos[cAndar, cQuarto].NomeHospede = "";
                    quartos[cAndar, cQuarto].IDHospede = "";
                    quartos[cAndar, cQuarto].DataCheckIn = "";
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
                Console.WriteLine("*     A. Listar Quartos.            *");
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
                    case 'a':  // Listar estadoQuartos.
                    case 'A':
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine("Listagem dos Quartos:");
                            for (int cAndar = 0; cAndar < NUMANDARES; cAndar++)
                            {
                                Console.WriteLine($"- Andar {cAndar + 1}: ");
                                for (int cQuarto = 0; cQuarto < NUMQUARTOSPORANDAR; cQuarto++)
                                {
                                    Console.Write($"   -> Quarto {cAndar + 1}.0{cQuarto + 1}: ");
                                    if (quartos[cAndar, cQuarto].Estado == LIVRE)
                                        Console.WriteLine("livre.");
                                    else if (quartos[cAndar, cQuarto].Estado == RESERVADO)
                                        Console.WriteLine("reservado:"
                                            + " Sr./Sra. " + quartos[cAndar, cQuarto].NomeHospede
                                            + ", Data Reserva:" + quartos[cAndar, cQuarto].DataCheckIn
                                            + ".");
                                    else
                                        Console.WriteLine("ocupado:"
                                            + " Sr./Sra. " + quartos[cAndar, cQuarto].NomeHospede
                                            + ", Data Check-in:" + quartos[cAndar, cQuarto].DataCheckIn
                                            + ".");
                                } // Fim do ciclo "for" dos estadoQuartos num andar.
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
                            string nunAndarS = Console.ReadLine();
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            string numestadoQuartos = Console.ReadLine();


                            // 01. Verificar se as respostas foram vazias.
                            if (string.IsNullOrEmpty(nunAndarS) || string.IsNullOrEmpty(numestadoQuartos))
                            {
                                string mensagem = "";
                                if (string.IsNullOrEmpty(nunAndarS))
                                    mensagem = "Não escolheu um andar! \n";
                                if (string.IsNullOrEmpty(numestadoQuartos))
                                    mensagem += "\nNão escolheu um quarto! ";
                                Console.WriteLine(mensagem);
                            } // 02. Respostas não vazias e não numéricas.
                            else if (!int.TryParse(nunAndarS, out int numAndar))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de andar!");
                            }
                            else if (!int.TryParse(numestadoQuartos, out int numQuarto))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de quarto!");
                            }
                            else // Valores numéricos de numAndar e numQuarto.
                            {
                                // 04. Verificar intervalo de valores válidos
                                if (numAndar < 1 || numAndar > NUMANDARES)
                                {
                                    Console.WriteLine("Valor inválido de andar!");
                                    Console.WriteLine("Os valores de andares válidos"
                                        + " vão de 1 a " + NUMANDARES + "!!");
                                }
                                else if (numQuarto < 1 || numQuarto > NUMQUARTOSPORANDAR)
                                {
                                    Console.WriteLine("Valor inválido de quarto!");
                                    Console.WriteLine("Os valores de estadoQuartos válidos"
                                        + " vão de 1 a " + NUMQUARTOSPORANDAR + "!!");
                                }
                                else // Valores válidos de numAndar e numQuarto.
                                {
                                    // 05. Verificar se o quarto não está livre.
                                    if (quartos[numAndar - 1, numQuarto - 1].Estado!= LIVRE)
                                    {
                                        Console.WriteLine("O quarto selecionado não está disponível!");
                                    }
                                    else
                                    {
                                        Console.Write("Qual é o nome do hóspede: ");
                                       quartos[numAndar - 1, numQuarto - 1].NomeHospede = Console.ReadLine();

                                        Console.Write("Identificação do hóspede: ");
                                        quartos[numAndar - 1, numQuarto - 1].IDHospede = Console.ReadLine();

                                        Console.Write("Data da reserva (dd/mm/yyyy): ");
                                        quartos[numAndar - 1, numQuarto - 1].DataCheckIn = Console.ReadLine();
                                        quartos[numAndar - 1, numQuarto - 1].Estado = RESERVADO;
                                        Console.WriteLine("Quarto reservado com sucesso!");
                                    }
                                } // Fim do else de valores válidos de numAndar e numQuarto.


                            } // Fim do else de respostas não vazias e numéricas.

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
                            Console.WriteLine("Check-in:");
                            Console.Write("Qual é o andar (1-" + NUMANDARES + ")? ");
                            string nunAndarS = Console.ReadLine();
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            string numestadoQuartos = Console.ReadLine();


                            // 01. Verificar se as respostas foram vazias.
                            if (string.IsNullOrEmpty(nunAndarS) || string.IsNullOrEmpty(numestadoQuartos))
                            {
                                string mensagem = "";
                                if (string.IsNullOrEmpty(nunAndarS))
                                    mensagem = "Não escolheu um andar! \n";
                                if (string.IsNullOrEmpty(numestadoQuartos))
                                    mensagem += "\nNão escolheu um quarto! ";
                                Console.WriteLine(mensagem);
                            } // 02. Respostas não vazias e não numéricas.
                            else if (!int.TryParse(nunAndarS, out int numAndar))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de andar!");
                            }
                            else if (!int.TryParse(numestadoQuartos, out int numQuarto))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de quarto!");
                            }
                            else // Valores numéricos de numAndar e numQuarto.
                            {
                                // 04. Verificar intervalo de valores válidos
                                if (numAndar < 1 || numAndar > NUMANDARES)
                                {
                                    Console.WriteLine("Valor inválido de andar!");
                                    Console.WriteLine("Os valores de andares válidos"
                                        + " vão de 1 a " + NUMANDARES + "!!");
                                }
                                else if (numQuarto < 1 || numQuarto > NUMQUARTOSPORANDAR)
                                {
                                    Console.WriteLine("Valor inválido de quarto!");
                                    Console.WriteLine("Os valores de estadoQuartos válidos"
                                        + " vão de 1 a " + NUMQUARTOSPORANDAR + "!!");
                                }
                                else // Valores válidos de andar e quarto.
                                {
                                    // 05. Verificar se o quarto já está OCUPADO.
                                    if(quartos[numAndar - 1, numQuarto - 1].Estado == OCUPADO)
                                    {
                                        Console.WriteLine("O quarto selecionado "
                                            + "já está ocupado!");
                                    }
                                    else // Quarto disponível.
                                    {
                                        if (quartos[numAndar - 1, numQuarto - 1].Estado == LIVRE)
                                        {
                                            Console.WriteLine("Nome do hóspede: ");
                                            quartos[numAndar - 1, numQuarto - 1].NomeHospede = Console.ReadLine();

                                            Console.WriteLine("Identificação do hóspede: ");
                                            quartos[numAndar - 1, numQuarto - 1].IDHospede = Console.ReadLine();
                                        }
                                        else
                                        {
                                            Console.WriteLine("O quarto selecionado "
                                                + "está reservado.");
                                        }
                                        // Obter a data e hora do sistema.
                                        DateTime agora = DateTime.Now;

                                        quartos[numAndar - 1, numQuarto - 1].DataCheckIn = agora.ToString("dd/MM/yyyy");

                                        quartos[numAndar - 1, numQuarto - 1].Estado = OCUPADO;
                                        Console.WriteLine("Check-in efetuado com sucesso!");
                                    }
                                } // else  // Valores válidos de andar e quarto.


                            } // Fim do else de respostas não vazias e numéricas.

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
                            Console.WriteLine("Check-out:");
                            Console.Write("Qual é o andar (1-" + NUMANDARES + ")? ");
                            string nunAndarS = Console.ReadLine();
                            Console.Write("Qual é o quarto (1-"
                                + NUMQUARTOSPORANDAR + ")? ");
                            string numestadoQuartos = Console.ReadLine();


                            // 01. Verificar se as respostas foram vazias.
                            if (string.IsNullOrEmpty(nunAndarS) || string.IsNullOrEmpty(numestadoQuartos))
                            {
                                string mensagem = "";
                                if (string.IsNullOrEmpty(nunAndarS))
                                    mensagem = "Não escolheu um andar! \n";
                                if (string.IsNullOrEmpty(numestadoQuartos))
                                    mensagem += "\nNão escolheu um quarto! ";
                                Console.WriteLine(mensagem);
                            } // 02. Respostas não vazias e não numéricas.
                            else if (!int.TryParse(nunAndarS, out int numAndar))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de andar!");
                            }
                            else if (!int.TryParse(numestadoQuartos, out int numQuarto))
                            {
                                Console.WriteLine("Não inseriu um valor númerico de quarto!");
                            }
                            else // Valores numéricos de numAndar e numQuarto.
                            {
                                // 04. Verificar intervalo de valores válidos
                                if (numAndar < 1 || numAndar > NUMANDARES)
                                {
                                    Console.WriteLine("Valor inválido de andar!");
                                    Console.WriteLine("Os valores de andares válidos"
                                        + " vão de 1 a " + NUMANDARES + "!!");
                                }
                                else if (numQuarto < 1 || numQuarto > NUMQUARTOSPORANDAR)
                                {
                                    Console.WriteLine("Valor inválido de quarto!");
                                    Console.WriteLine("Os valores de estadoQuartos válidos"
                                        + " vão de 1 a " + NUMQUARTOSPORANDAR + "!!");
                                }
                                else // Valores válidos de numAndar e numQuarto.
                                {
                                    // 05. Verificar se o quarto já está livre.
                                    if (quartos[numAndar - 1, numQuarto - 1].Estado == LIVRE)
                                    {
                                        Console.WriteLine("O quarto selecionado já está livre!");
                                    }
                                    else // Quarto ocupado ou reservado.
                                    {
                                        quartos[numAndar - 1, numQuarto - 1].NomeHospede = "";
                                        quartos[numAndar - 1, numQuarto - 1].IDHospede = "";
                                        quartos[numAndar - 1, numQuarto - 1].DataCheckIn = "";
                                        quartos[numAndar - 1, numQuarto - 1].Estado = LIVRE;
                                        Console.WriteLine("Check-out realizado com sucesso!");
                                    }
                                } // Fim do else de valores válidos de numAndar e numQuarto.


                            } // Fim do else de respostas não vazias e numéricas.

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

    } // Fim da classe "C090102_Ex02_Pensao_V04_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap09_EstruturasHeterogeneas".