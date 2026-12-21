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
//* Versão 9.0 - Alterar as funções de "ocuparLugar()" e 
//*             "libertarLugar()" para que não devolvam
//*             quaisquer dados.
//*             - passagem de argumentos por:
//*             referência ou endereço ou ponteiro:
//*             tem -se acesso sempre á versão mais atual
//*             do argumento.
//*             valor: qualquer alteração efetuada dentro de 
//*             uma função do valor não é reconhecida
//*             fora da mesma.
//*
//* Versão 10.0 - Aperfeiçoar o código do programa de acordo com 
//*             os princípios da análise "top-down".
//*             Criação de função de ciclo principal.
//*
//* Versão 11.0 - Melhoria da modularização do menu e respetivas
//*             funções para melhor reaproveitamento do código.
//*             Aplicação do seguinte princípio da programação:
//*             "Se repetir um conjunto de instruções, coloque essas
//*             instruções dentro de uma função" - criação de uma
//*             função de pausa.
//*
//* Versão 12.0 - Acrescentar ou criar uma estrutura de dados que
//*             caracteriza um lugar do parque e adaptar o código.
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
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UFCD5089_Turma04_Console.Cap18_Streams.Cap_1802;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class C180202_ParqueDeEstacionamento_V15_St_Fich_EnD_Bruna
    {
        // ********************************************
        //* Definição da Estrutura de Dados
        //**********************************************
        struct Lugar
        {
            public int estado;
            public string matricula;
            public string dataEntrada;
            public string horaEntrada;
        } // Fim da estrutura "Lugar".

        // ********************************************
        //* Função Principal do Programa
        //**********************************************
        public static void MainC180202(string[] args)
        {
            // 01. Dados
            //  01.01 Definição de constantes.
            const int NUMLUGARES = 7;
            const int LIVRE = 0, OCUPADO = 1;

            // 01.02 Declaração variáveis
            Lugar[] lugares = new Lugar[NUMLUGARES];

            //02.Algoritmo
            lugares = inicializaParque(lugares, LIVRE);
            lugares = carregarLugares(lugares);
            cicloPrincipal(lugares, LIVRE, OCUPADO);
            despedida();

        } // Fim da função "Main()".

        // ********************************************
        //* Definição das Funções do Programa
        //**********************************************

        // ********************************************
        //*Função "inicializaParque()"
        //**********************************************
        static Lugar[] inicializaParque(Lugar[] lugares, int estadoInicial) // parâmetros
        {
            for (int contaLugar = 0; contaLugar < lugares.Length; contaLugar++)
            {
                lugares[contaLugar] = inicializaLugar(lugares[contaLugar], estadoInicial);
            }

            return lugares;
        } // Fim da função "inicializaParque()".

        // ********************************************
        //*Função "inicializaLugar()"
        //**********************************************
        static Lugar inicializaLugar(Lugar lugar, int livre)
        {
            lugar.estado = livre;
            lugar.matricula = "";
            lugar.dataEntrada = "";
            lugar.horaEntrada = "";

            return lugar;
        } // Fim da função "inicializaLugar()".

        // ********************************************
        //* Função "cicloPrincipal()".
        //**********************************************
        static void cicloPrincipal(Lugar[] lugares, int livre, int ocupado)
        {
            // 01. Dados Locais da função
            const int NUMOPCOES = 4;
            const string TITULO = "*            Parque Gest            *";


            bool queroSair = false;
            char escolha = '\0';

            string[] opcoesMenu = new string[NUMOPCOES];

            // 02. Algoritmo
            opcoesMenu = inicializaMenu(opcoesMenu);
            do
            {
                mostraMenu(TITULO, opcoesMenu);
                escolha = obtemEscolha(escolha);
                queroSair = processaEscolha(escolha, lugares, livre, ocupado, NUMOPCOES, queroSair);

            } while (!queroSair);


        } // Fim da função "cicloPrincipal()".

        //****************************************************
        //* Função "guardarLugares()"
        //****************************************************
        static void guardarLugares(Lugar[] lugares, int livre = 0)
        {
            string nomeFicheiro = "parqueStEncriptado.txt";

            try
            {
                using (StreamWriter objEscrita =
                    new StreamWriter(nomeFicheiro))
                {

                    for (int contaLugar = 0; contaLugar < lugares.Length; contaLugar++)
                    {
                        string estado = "";

                        if (lugares[contaLugar].estado == livre)
                            estado = "L";
                        else
                            estado = "O";

                        string estadoEncriptado =
                            C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(estado);
                        string matriculaEncriptada =
                            C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(lugares[contaLugar].matricula ?? "");
                        string dataEntradaEncriptada =
                            C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(lugares[contaLugar].dataEntrada ?? "");
                        string horaEntradaEncriptada =
                            C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(lugares[contaLugar].horaEntrada ?? "");

                        objEscrita.WriteLine(estadoEncriptado);
                        objEscrita.WriteLine(matriculaEncriptada);
                        objEscrita.WriteLine(dataEntradaEncriptada);
                        objEscrita.WriteLine(horaEntradaEncriptada);

                    } // Fim do "for".
                } // Fim do "using".
            }
            catch (Exception e)
            {

                Console.WriteLine($"Erro na escrita no ficheiro \"{nomeFicheiro}\"!");

            }

        } // Fim da função "guardarLugares()".

        //****************************************************
        //* Função "carregarLugares()"
        //****************************************************
        static Lugar[] carregarLugares(Lugar[] lugares)
        {
            string nomeFicheiro = "parqueStEncriptado.txt";

            try
            {

                if (File.Exists(nomeFicheiro))
                {

                    using (StreamReader objLeitura =
                        new StreamReader(nomeFicheiro))
                    {

                        for (int contaLugar = 0; contaLugar < lugares.Length;
                            contaLugar++)
                        {

                            string linhaEstado = objLeitura.ReadLine();
                            string linhaMatricula = objLeitura.ReadLine();
                            string linhaData = objLeitura.ReadLine();
                            string linhaHora = objLeitura.ReadLine();

                            if (linhaEstado != null)
                            {
                                string estadoDesencriptado =
                                    C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaEstado);

                                if (estadoDesencriptado == "L")
                                    lugares[contaLugar].estado = 0;
                                else
                                    lugares[contaLugar].estado = 1;

                                string matriculaDesencriptada =
                                    C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaMatricula);
                                string dataEntradaDesencriptada =
                                    C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaData);
                                string horaEntradaDesencriptada =
                                    C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaHora);

                                lugares[contaLugar].matricula = matriculaDesencriptada;
                                lugares[contaLugar].dataEntrada = dataEntradaDesencriptada;
                                lugares[contaLugar].horaEntrada = horaEntradaDesencriptada;
                            }

                        } // Fim do "for".

                    } // Fim do "using".

                } // Fim do "if".
            } // Fim do "try".
            catch (Exception e)
            {

                Console.WriteLine($"Erro na leitura do ficheiro \"{nomeFicheiro}\"!");
            }

            return lugares;
        } // Fim da função "carregarLugares()".

        // ********************************************
        //*Função "inicializaMenu()"
        //**********************************************
        static string[] inicializaMenu(string[] opcoesMenu)
        {
            opcoesMenu[0] = "*     A. Listar lugares.            *";
            opcoesMenu[1] = "*     B. Ocupar lugar.              *";
            opcoesMenu[2] = "*     C. Libertar lugar.            *";
            opcoesMenu[3] = "*     D. Sair do Programa.          *";

            return opcoesMenu;
        } // Fim da função "inicializaMenu()".

        // ********************************************
        //*Função "definirCores()"
        //**********************************************
        static void definirCores()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
        } // Fim da função "definirCores()".

        // ********************************************
        //*Função "mostraMenu()"
        //**********************************************
        static void mostraMenu(string titulo, string[] opcoesMenu)
        {
            Console.Clear(); // Limpa o ecrã.
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("*************************************");
            Console.WriteLine("*                                   *");
            Console.WriteLine(titulo);
            Console.WriteLine("*                                   *");
            for (int cOpcao = 0; cOpcao < opcoesMenu.Length; cOpcao++)
            {
                Console.WriteLine(opcoesMenu[cOpcao]);
            }
            Console.WriteLine("*                                   *");
            Console.WriteLine("*************************************");
            Console.WriteLine();  // Linha vazia.

        } // Fim da função "mostraMenu()".

        // ********************************************
        //*Função "processaResposta()"
        //**********************************************
        static char processaResposta(string resposta, char valorPredefinido)
        {
            char saida = '\0';

            // Se a resposta for <ENTER>.
            if (string.IsNullOrEmpty(resposta))
            {
                // Escolha predefinida.
                saida = valorPredefinido;
            }
            else
            {
                // escolha é o primeiro caractere da "string".
                saida = resposta[0];
            }

            return saida;

        } // Fim da função "processaResposta()".

        // ********************************************
        //*Função "obtemEscolha()"
        //**********************************************
        static char obtemEscolha(char escolha)
        {
            Console.Write("Qual é a sua escolha (A-D) [A]? ");
            string respostaEsc = Console.ReadLine();
            Console.WriteLine();
            escolha = processaResposta(respostaEsc, 'A');

            return escolha;
        } // Fim da função "obtemEscolha()".

        // ********************************************
        //*Função "processaEscolha()"
        //**********************************************
        static bool processaEscolha(char escolha, Lugar[] lugares, int livre, int ocupado,
            int numOpcoes, bool queroSair)
        {
            switch (escolha)
            {
                case 'A':  // Listar Lugares.
                case 'a':
                    {
                        listarLugares(lugares, livre);
                        break;
                    }
                case 'B':  // Ocupar lugar.
                case 'b':
                    {
                        ocuparLugar2(lugares, ocupado);
                        guardarLugares(lugares);
                        break;
                    }
                case 'C':  // Libertar lugar.
                case 'c':
                    {
                        libertarLugar2(lugares, livre);
                        guardarLugares(lugares);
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
                        escolhaInvalida(numOpcoes);
                        break;
                    }
            }   // Fim do "switch".

            return queroSair;
        } //Fim da função "processaEscolha()".

        // ********************************************
        //*Função "listarLugares()"
        //**********************************************
        static void listarLugares(Lugar[] lugares, int livre)
        {
            definirCores();
            Console.WriteLine("Listagem de lugares");
            for (int contaLugar = 0; contaLugar < lugares.Length;
                contaLugar++)
            {
                Console.Write($" -> Lugar {contaLugar + 1}: ");
                if (lugares[contaLugar].estado == livre)
                {
                    Console.WriteLine("livre.");
                }
                else
                {
                    Console.Write("ocupado: ");
                    Console.Write($"Matrícula: {lugares[contaLugar].matricula}, ");
                    Console.Write($"Data de entrada: {lugares[contaLugar].dataEntrada}, ");
                    Console.Write($"Hora de entrada: {lugares[contaLugar].horaEntrada}.");
                    Console.WriteLine();
                }
            }
            pausa();
        } // Fim da função "listarLugares()".

        // ********************************************
        //*Função "obtemNumLugar()"
        //* Devolve o número do lugar válido (1 até N)
        //* ou 0 se a entrada for inválida.
        //**********************************************
        static int obtemNumLugar(Lugar[] lugares, string acao)
        {
            Console.Write("Qual é o lugar a " + acao + " (1-"
                + lugares.Length + ")? ");
            string entradaLugar = Console.ReadLine();
            int numLugar = 0;

            // Verificar se a resposta está vazia.
            if (string.IsNullOrEmpty(entradaLugar))
            {
                Console.WriteLine("Não escolheu qualquer lugar!");
                return 0;
            }
            if (!int.TryParse(entradaLugar, out numLugar))
            {
                Console.WriteLine("Não inseriu valor numérico!");
                return 0;
            }
            if (numLugar < 1 || numLugar > lugares.Length)
            {
                Console.WriteLine("Valor indicado fora da gama "
                    + "permitida!");
                Console.WriteLine("Os lugares válidos vão de 1 até "
                    + lugares.Length + "!");
                return 0;
            }

            return numLugar;
        } // Fim da função "obtemNumLugar()".

        // ********************************************
        //*Função "ocuparLugar()"
        //**********************************************
        static Lugar[] ocuparLugar(Lugar[] lugares, int ocupado)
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
                    if (lugares[numLugar - 1].estado == ocupado)
                    {
                        Console.WriteLine("Lugar já está ocupado!");
                    }
                    else
                    {
                        Console.Write("Matrícula: ");
                        lugares[numLugar - 1].matricula = Console.ReadLine();
                        DateTime agora = DateTime.Now;
                        lugares[numLugar - 1].dataEntrada = agora.ToString("dd/MM/yyyy");
                        lugares[numLugar - 1].horaEntrada = agora.ToString("HH:mm:ss");
                        lugares[numLugar - 1].estado = ocupado;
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
        static void ocuparLugar2(Lugar[] lugares, int ocupado)
        {
            definirCores();
            Console.WriteLine("Marcação de um lugar:");
            int numLugar = obtemNumLugar(lugares, "ocupar");

            if (numLugar != 0) // Valor de lugar válido.
            {
                if (lugares[numLugar - 1].estado == ocupado)
                {
                    Console.WriteLine("Lugar já está ocupado!");
                }
                else
                {
                    Console.Write("Matrícula: ");
                    lugares[numLugar - 1].matricula = Console.ReadLine();
                    DateTime agora = DateTime.Now;
                    lugares[numLugar - 1].dataEntrada = agora.ToString("dd/MM/yyyy");
                    lugares[numLugar - 1].horaEntrada = agora.ToString("HH:mm:ss");
                    lugares[numLugar - 1].estado = ocupado;
                    Console.WriteLine("Lugar ocupado com sucesso!");
                }
            }
            pausa();
        } // Fim da função "ocuparLugar2()".

        // ********************************************
        //*Função "libertarLugar()"
        //**********************************************
        static Lugar[] libertarLugar(Lugar[] lugares, int livre)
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
                    if (lugares[numLugar - 1].estado == livre)
                    {
                        Console.WriteLine("Lugar já está livre!");
                    }
                    else
                    {
                        lugares[numLugar - 1] = inicializaLugar(lugares[numLugar - 1], livre);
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
        static void libertarLugar2(Lugar[] lugares, int livre)
        {
            definirCores();
            Console.WriteLine("Libertação de um lugar:");
            int numLugar = obtemNumLugar(lugares, "libertar");

            if (numLugar != 0) // Valor de lugar válido.
            {
                if (lugares[numLugar - 1].estado == livre)
                {
                    Console.WriteLine("Lugar já está livre!");
                }
                else
                {
                    lugares[numLugar - 1] = inicializaLugar(lugares[numLugar - 1], livre);
                    Console.WriteLine("Lugar libertado com sucesso!");
                }
            }
            pausa();
        } // Fim da função "libertarLugar2()".

        // ********************************************
        //*Função "sairDoPrograma()"
        //**********************************************
        static bool sairDoPrograma(bool queroSair)
        {
            definirCores();
            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
            char resposta = '\0';
            string respostaS = Console.ReadLine();
            // Carregou-se em ENTER.
            resposta = processaResposta(respostaS, 'N');

            if (resposta == 's' || resposta == 'S')
                queroSair = true;

            return queroSair;
        } // Fim da função "sairDoPrograma()".

        // ********************************************
        //*Função "escolhaInvalida()"
        //**********************************************
        static void escolhaInvalida(int numOpcoes)
        {
            char ultimaOpcao = (char)('A' + numOpcoes - 1);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Escolha inválida!");
            Console.WriteLine($"As escolhas vão de A a {ultimaOpcao}!");
            pausa();

        } // Fim da função "escolhaInvalida()".

        // ********************************************
        //*Função "pausa()"
        //**********************************************
        static void pausa()
        {
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "pausa()".

        // ********************************************
        //*Função "despedida()"
        //**********************************************
        static void despedida()
        {
            definirCores();
            Console.WriteLine();
            Console.WriteLine("Obrigado por utilizar o Parque Gest. Até breve!");
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para terminar ... ");
            Console.ReadLine();
        } // Fim da função "despedida()".

    } // Fim classe da "C180202_ParqueDeEstacionamento_V15_St_Fich_EnD_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap18_Streams".