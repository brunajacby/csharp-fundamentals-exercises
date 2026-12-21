//***************************************************************************
//* Capítulo 10 - Funções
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
//* Versão 7.0 - Apresentar o código com funções.
//*
//* Versão 8.0 - Aplicar a análise top-down a função
//*             "processaEscolha()".
//*
//* Versão 9.0 - Alterar as funações de "ocuparLugar()" e 
//*             "liberatrLugar()" para que não devolvam
//*             quaisquer dados.
//*             - passagem de argumentos por:
//*             referência ou endereço ou ponteiro:
//*             tem -se acesso sempre á versão mais atual
//*             do argumento.
//*             valor: qualquer alteração efetuada dentro de 
//*             uma função do valor não é reconhecida
//*             fora da mesma.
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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap10_Funcoes
{
    internal class C100103_Ex03_ParqueDeEstacionamento_V09_Bruna
    {
        // ********************************************
        //* Função Principal do Programa
        //**********************************************
        public static void MainC100103(string[] args)
        {
            // 01. Dados
            //  01.01 Definição de constantes.
            const int NUMLUGARES = 7;
            const int LIVRE = 0, OCUPADO = 1;

            // 01.02 Declaração variáveis
            bool queroSair = false;
            char escolha = '\0';
            int[] lugares = new int[NUMLUGARES];

            //02.Algoritimo
            lugares = inicializaParque(lugares, LIVRE);

            do
            {
                mostraMenu();
                escolha = obtemEscolha(escolha);
                queroSair = processaEscolha(escolha, lugares, LIVRE, OCUPADO, queroSair);
            } while (!queroSair);

            despedida();

        } // Fim da função "Main()".

        // ********************************************
        //* Definição das Funções do Programa
        //**********************************************

        // ********************************************
        //*Função "inicializaParque()"
        //**********************************************
        static int[] inicializaParque(int[] lugares, int estadoInicial) // parâmetros
        {
            for (int contaLugar = 0; contaLugar < lugares.Length; contaLugar++)
            {
                lugares[contaLugar] = estadoInicial;
            }

            return lugares;
        } // Fim da função "inicializaParque()".

        // ********************************************
        //*Função "mostraMenu()"
        //**********************************************
        static void mostraMenu()
        {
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

        } // Fim da função "mostraMenu()"

        // ********************************************
        //*Função "obtemEscolha()"
        //**********************************************
        static char obtemEscolha(char escolha)
        {
            Console.WriteLine("Qual é a sua escolha (A-D) [A]");
            string respostaEsc = Console.ReadLine();
            Console.WriteLine();

            // Se a resposta for <ENTER>.
            if (string.IsNullOrEmpty(respostaEsc))
            {
                //Escolha predefinida.
                escolha = 'A';
            }
            else
            {
                // escolha é o primeiro caractere da "String".
                escolha = respostaEsc[0];
            }

            return escolha;
        } // Fim da função"obtemEscolha()".

        // ********************************************
        //*Função "processaEscolha()"
        //**********************************************
        static bool processaEscolha(char escolha, int[] lugares, int livre, int ocupado, bool queroSair)
        {
            switch (escolha)
            {
                case 'A':  // Listar Lugares.
                case 'a':
                    {
                        listarLugares(lugares, livre); break;
                    }
                case 'B':  // Ocupar lugar.
                case 'b':
                    {
                        ocuparLugar2(lugares, ocupado);
                        break;
                    }
                case 'C':  // Libertar lugar.
                case 'c':
                    {
                        libertarLugar2(lugares, livre);
                        break;
                    }
                case 'd':
                case 'D':  // Sair do programa.
                    {
                        queroSair = sairDoPrograma(queroSair);
                        break;
                    }
                default:   // Escolha inválida.
                    {
                        escolhaInvalida();
                        break;
                    }
            }   // Fim do "switch".

            return queroSair;
        } //Fim da função "processaEscolha()".

        // ********************************************
        //*Função "listarLugares()"
        //**********************************************
        static void listarLugares(int[] lugares, int livre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Listagem de lugares");
            for (int contaLugar = 0; contaLugar < lugares.Length;
                contaLugar++)
            {
                Console.Write($" -> Lugar {contaLugar + 1}: ");
                if (lugares[contaLugar] == livre)
                    Console.WriteLine("livre.");
                else
                    Console.WriteLine("ocupado.");
            }
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "listarLugares()".

        // ********************************************
        //*Função "ocuparLugar()"
        //**********************************************
        static int[] ocuparLugar(int[] lugares, int ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Marcação de um lugar:");
            Console.Write("Qual é o lugar a ocupar (1-"
                + lugares.Length + ")? ");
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
                if (numLugar < 1 || numLugar > lugares.Length)
                {
                    Console.WriteLine("Valor indicado fora da gama "
                        + "permitida!");
                    Console.WriteLine("Os lugares válidos vão de 1 até "
                        + lugares.Length + "!");
                }
                else // Valor de lugar válido.
                {
                    if (lugares[numLugar - 1] == ocupado)
                    {
                        Console.WriteLine("Lugar já está ocupado!");
                    }
                    else
                    {
                        lugares[numLugar - 1] = ocupado;
                        Console.WriteLine("Lugar ocupado com sucesso!");
                    }
                }
            }
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();

            return lugares;
        } // Fim da função "ocuparLugar()".

        // ********************************************
        //*Função "ocuparLugar2()" - Não devolve dados
        //**********************************************
        static void ocuparLugar2(int[] lugares, int ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Marcação de um lugar:");
            Console.Write("Qual é o lugar a ocupar (1-"
                + lugares.Length + ")? ");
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
                if (numLugar < 1 || numLugar > lugares.Length)
                {
                    Console.WriteLine("Valor indicado fora da gama "
                        + "permitida!");
                    Console.WriteLine("Os lugares válidos vão de 1 até "
                        + lugares.Length + "!");
                }
                else // Valor de lugar válido.
                {
                    if (lugares[numLugar - 1] == ocupado)
                    {
                        Console.WriteLine("Lugar já está ocupado!");
                    }
                    else
                    {
                        lugares[numLugar - 1] = ocupado;
                        Console.WriteLine("Lugar ocupado com sucesso!");
                    }
                }
            }
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "ocuparLugar2()".

        // ********************************************
        //*Função "libertarLugar()"
        //**********************************************
        static int[] libertarLugar(int[] lugares, int livre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Libertação de um lugar:");
            Console.Write("Qual é o lugar a libertar (1-"
                + lugares.Length + ")? ");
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
                if (numLugar < 1 || numLugar > lugares.Length)
                {
                    Console.WriteLine("Valor indicado fora da gama "
                        + "permitida!");
                    Console.WriteLine("Os lugares válidos vão de 1 até "
                        + lugares.Length + "!");
                }
                else // Valor de lugar válido.
                {
                    if (lugares[numLugar - 1] == livre)
                    {
                        Console.WriteLine("Lugar já está livre!");
                    }
                    else
                    {
                        lugares[numLugar - 1] = livre;
                        Console.WriteLine("Lugar libertado com sucesso!");
                    }
                }
            }
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();

            return lugares;
        } // Fim da função "libertarLugar()".

        // ********************************************
        //*Função "libertarLugar2()" - Não devolve dados
        //**********************************************
        static void libertarLugar2(int[] lugares, int livre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Libertação de um lugar:");
            Console.Write("Qual é o lugar a libertar (1-"
                + lugares.Length + ")? ");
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
                if (numLugar < 1 || numLugar > lugares.Length)
                {
                    Console.WriteLine("Valor indicado fora da gama "
                        + "permitida!");
                    Console.WriteLine("Os lugares válidos vão de 1 até "
                        + lugares.Length + "!");
                }
                else // Valor de lugar válido.
                {
                    if (lugares[numLugar - 1] == livre)
                    {
                        Console.WriteLine("Lugar já está livre!");
                    }
                    else
                    {
                        lugares[numLugar - 1] = livre;
                        Console.WriteLine("Lugar libertado com sucesso!");
                    }
                }
            }
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "libertarLugar2()".

        // ********************************************
        //*Função "sairDoPrograma()"
        //**********************************************
        static bool sairDoPrograma(bool queroSair)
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

             return queroSair;
        } // Fim da função "sairDoPrograma()".

        // ********************************************
        //*Função "escolhaInvalida()"
        //**********************************************
        static void escolhaInvalida()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Escolha inválida.");
            Console.WriteLine("As escolhas vão de A a D.");
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "escolhaInvalida()".

        // ********************************************
        //*Função "despedida()"
        //**********************************************
        static void despedida()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine();
            Console.WriteLine("Obrigado por utilizar o Parque Gest. Até breve!");
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para terminar ... ");
            Console.ReadLine();
        } // Fim da função "despedida()".

    } // Fim classe da "C100103_ParqueDeEstacionamento_V09_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap10_Funcoes".