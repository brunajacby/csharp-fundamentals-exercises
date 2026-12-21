//***************************************************************************
//* Capítulo 10 - Funções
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
//*     Versão 01: Consideração das especificações com reduzida
//*                 validação de entradas.
//*
//*     Versão 02: Efetuar a validação pela negativa dos dados de entrada.
//*
//*     Versão 05: Organizar o código em funções.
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
//*     02.01 Inicializa a pensão (todos os quartos livres).
//*     02.02 Ciclo principal do programa:
//*             - Mostra o menu de opções;
//*             - Obtém a escolha do utilizador;
//*             - Processa a escolha.
//*     02.03 Despedida.
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class C180106_Pensao_V08_Fich_Bruna
    {
        //***********************************************************************
        //* Função principal do programa "Main()"
        //***********************************************************************
        public static void MainC180106(string[] args)
        {
            // 01. Dados
            const int NUMANDARES = 3, NUMQUARTOSPORANDAR = 7;
            const char LIVRE = 'L', RESERVADO = 'R', OCUPADO = 'O';

            char escolha = '\0';
            bool queroSair = false;

            char[,] estadoQuartos = new char[NUMANDARES, NUMQUARTOSPORANDAR];

            // 02. Algoritmo
            estadoQuartos = inicializaPensao(estadoQuartos, LIVRE);
            estadoQuartos = carregarQuartos(estadoQuartos);
            cicloPrincipal(estadoQuartos, LIVRE, RESERVADO, OCUPADO);

            despedida();

        } // Fim da função "Main()".

        //***********************************************************************
        //* Definição das Outras Funções do Programa
        //***********************************************************************

        //***********************************************************************
        //* Função "inicializaPensao()"
        //***********************************************************************
        static char[,] inicializaPensao(char[,] estadoQuartos, char estadoInicial)
        {

            for (int cAndar = 0; cAndar < estadoQuartos.GetLength(0); cAndar++)
            {
                for (int cQuarto = 0; cQuarto < estadoQuartos.GetLength(1); cQuarto++)
                {
                    estadoQuartos[cAndar, cQuarto] = estadoInicial;
                }
            }
            return estadoQuartos;
        } // Fim da função "inicializaPensao()".

        //***********************************************************************
        //* Função "cicloPrincipal()"
        //***********************************************************************
        static void cicloPrincipal(char[,] estadoQuartos, char livre, char reservado,
            char ocupado)
        {
            // 01. Dados Locais da função
            const int NUMOPCOES = 5;
            const string TITULO = "*            Pensão Gest            *";


            bool queroSair = false;
            char escolha = '\0';

            string[] opcoesMenu = new string[NUMOPCOES];

            // 02. Algoritmo
            opcoesMenu = inicializaMenu(opcoesMenu);
            do
            {
                mostraMenu(TITULO, opcoesMenu);
                escolha = obtemEscolha(escolha, NUMOPCOES);
                queroSair = processaEscolha(escolha, estadoQuartos,
                    livre, reservado, ocupado, NUMOPCOES,
                    queroSair);

            } while (!queroSair);


        } // Fim da função "cicloPrincipal()".

        //****************************************************
        //* Função "guardarQuartos()"
        //****************************************************
        static void guardarQuartos(char[,] quartos)
        {

            string nomeFicheiro = "pensao.txt";


            try
            {

                using (StreamWriter objEscrita =
                        new StreamWriter(nomeFicheiro))
                {
                    for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
                    {

                        for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                        {
                            objEscrita.WriteLine(quartos[cAndar, cQuarto]);

                        } // Fim do "for" dos quartos num andar.
                    }  // Fim do "for" dos andares.
                } // Fim do "using".

            } // Fim do "try".
            catch (Exception e)
            {
                Console.WriteLine($"Erro ao escrever no ficheiro \"{nomeFicheiro}\"!");
            }

        } // Fim da função "guardarQuartos()".


        //****************************************************
        //* Função "carregarQuartos()"
        //****************************************************
        static char[,] carregarQuartos(char[,] quartos)
        {

            string nomeFicheiro = "pensao.txt";

            try
            {
                if (File.Exists(nomeFicheiro))
                {
                    using (StreamReader objLeitura =
                        new StreamReader(nomeFicheiro))
                    {
                        for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
                        {
                            for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                            {
                                string linha = objLeitura.ReadLine();
                                if (linha != null && linha.Length > 0)
                                {
                                    quartos[cAndar, cQuarto] = linha[0];
                                }
                            } // Fim do "for" dos quartos num andar.
                        }  // Fim do "for" dos andares.

                    } // Fim do "using".
                } // Fim do "if"
            } // Fim do "try".
            catch (Exception e)
            {

                Console.WriteLine($"Erro ao ler o ficheiro \"{nomeFicheiro}\"!");
            }

            return quartos;
        } // Fim da função "carregarQuartos()".

        //***********************************************************************
        //* Função "inicializaMenu()"
        //***********************************************************************
        static string[] inicializaMenu(string[] opcoesMenu)
        {
            //* 01. Preencher as opções.
            opcoesMenu[0] = "*     A. Listar quartos.            *";
            opcoesMenu[1] = "*     B. Reservar quarto.           *";
            opcoesMenu[2] = "*     C. Check-in.                  *";
            opcoesMenu[3] = "*     D. Check-out.                 *";
            opcoesMenu[4] = "*     E. Sair do programa.          *";
            return opcoesMenu;
        } // Fim da função "inicializaMenu()".

        //***********************************************************************
        //* Função "mostraMenu()"
        //***********************************************************************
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

        //***********************************************************************
        //* Função "processaResposta()"
        //***********************************************************************
        static char processaResposta(string resposta, char valorPredefinido)
        {
            char saida = '\0';

            if (string.IsNullOrEmpty(resposta))
            {
                saida = valorPredefinido;
            }
            else
            {
                // escolha é o primeiro caractere da "string".
                saida = resposta[0];

            }

            return saida;

        } // Fim da função "processaResposta()".

        //***********************************************************************
        //* Função "obtemEscolha()"
        //***********************************************************************
        static char obtemEscolha(char escolha, int numOpcoes)
        {
            char ultimaOpcao = (char)('A' + numOpcoes - 1);

            Console.Write($"Qual é a sua escolha (A-{ultimaOpcao}) [A]? ");
            string respostaEsc = Console.ReadLine();
            Console.WriteLine();
            escolha = processaResposta(respostaEsc, 'A');

            return escolha;
        } // Fim da função "obtemEscolha()".

        //***********************************************************************
        //* Função "processaEscolha()"
        //***********************************************************************
        static bool processaEscolha(char escolha, char[,] estadoQuartos,
            char livre, char reservado, char ocupado, int numOpcoes, bool queroSair)
        {

            switch (escolha)
            {
                case 'a':
                case 'A':
                    listarQuartos(estadoQuartos, livre, reservado); break;
                case 'b':
                case 'B':
                    reservarQuarto(estadoQuartos, reservado, ocupado);
                    guardarQuartos(estadoQuartos); break;
                case 'c':
                case 'C':
                    checkInQuarto(estadoQuartos, ocupado);
                    guardarQuartos(estadoQuartos); break;
                case 'd':
                case 'D':
                    checkOutQuarto(estadoQuartos, livre);
                    guardarQuartos(estadoQuartos); break;
                case 'e':
                case 'E':
                    queroSair = sairDoPrograma(queroSair); break;
                default:
                    escolhaInvalida(numOpcoes); break;

            } // Fim do "switch".

            return queroSair;

        } // Fim da função "processaEscolha()".

        //***********************************************************************
        //* Função "listarQuartos()"
        //***********************************************************************
        static void listarQuartos(char[,] estadoQuartos, char livre, char reservado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Listagem dos quartos:");
            //* 01. Percorrer os andares.
            for (int cAndar = 0; cAndar < estadoQuartos.GetLength(0); cAndar++)
            {
                Console.WriteLine($"- Andar {cAndar + 1}: ");
                //* 02. Percorrer os quartos do andar.
                for (int cQuarto = 0; cQuarto < estadoQuartos.GetLength(1); cQuarto++)
                {
                    //* 03. Mostrar o estado do quarto.
                    Console.Write($"   -> Quarto {cAndar + 1}.0{cQuarto + 1}: ");
                    if (estadoQuartos[cAndar, cQuarto] == livre)
                        Console.WriteLine("livre.");
                    else if (estadoQuartos[cAndar, cQuarto] == reservado)
                        Console.WriteLine("reservado.");
                    else
                        Console.WriteLine("ocupado.");
                }
                pausa();
            }
        } // Fim da função "listarQuartos()".

        //***********************************************************************
        //* Função "reservarQuarto()"
        //***********************************************************************
        static void reservarQuarto(char[,] estadoQuartos, char reservado, char ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Reservar quarto:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + estadoQuartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + estadoQuartos.GetLength(1) + ")? ");
            string numestadoQuartos = Console.ReadLine();


            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numestadoQuartos))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numestadoQuartos))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numestadoQuartos, out numQuarto))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {

                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > estadoQuartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(0) + "!!");

                }
                else if (numQuarto < 1 || numQuarto > estadoQuartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(1) + "!!");

                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto não está LIVRE.
                    if (estadoQuartos[numAndar - 1, numQuarto - 1] == reservado
                        || estadoQuartos[numAndar - 1, numQuarto - 1] == ocupado)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "não está disponível!");

                    }
                    else // Quarto livre.
                    {
                        estadoQuartos[numAndar - 1, numQuarto - 1] = reservado;
                        Console.WriteLine("Quarto reservado com sucesso!");
                    }

                } // else  // Valores válidos de andar e quarto.

            } // else  // Valores numéricos de numAndar e numQuarto.
            pausa();
        } // Fim da função "reservarQuarto()".

        //***********************************************************************
        //* Função "checkInQuarto()"
        //***********************************************************************
        static void checkInQuarto(char[,] estadoQuartos, char ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Check-in:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + estadoQuartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + estadoQuartos.GetLength(1) + ")? ");
            string numestadoQuartos = Console.ReadLine();


            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numestadoQuartos))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numestadoQuartos))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numestadoQuartos, out numQuarto))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {

                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > estadoQuartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(0) + "!!");

                }
                else if (numQuarto < 1 || numQuarto > estadoQuartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(1) + "!!");

                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto não está LIVRE.
                    if (estadoQuartos[numAndar - 1, numQuarto - 1] == ocupado)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "já está ocupado!");

                    }
                    else // Quarto livre.
                    {
                        estadoQuartos[numAndar - 1, numQuarto - 1] = ocupado;
                        Console.WriteLine("Quarto ocupado com sucesso!");
                    }

                } // else  // Valores válidos de andar e quarto.

            } // else  // Valores numéricos de numAndar e numQuarto.
            pausa();
        } // Fim da função "checkInQuarto()".

        //***********************************************************************
        //* Função "checkOutQuarto()"
        //***********************************************************************
        static void checkOutQuarto(char[,] estadoQuartos, char livre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Check-out:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + estadoQuartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + estadoQuartos.GetLength(1) + ")? ");
            string numestadoQuartos = Console.ReadLine();


            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numestadoQuartos))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numestadoQuartos))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numestadoQuartos, out numQuarto))
            {

                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {

                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > estadoQuartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(0) + "!!");

                }
                else if (numQuarto < 1 || numQuarto > estadoQuartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + estadoQuartos.GetLength(1) + "!!");

                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto já está LIVRE.
                    if (estadoQuartos[numAndar - 1, numQuarto - 1] == livre)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "já está livre!");

                    }
                    else // Quarto ocupado ou reservado.
                    {
                        estadoQuartos[numAndar - 1, numQuarto - 1] = livre;
                        Console.WriteLine("Quarto libertado com sucesso!");
                    }

                } // else  // Valores válidos de andar e quarto.

            } // else  // Valores numéricos de numAndar e numQuarto.
            pausa();
        } // Fim da função "checkOutQuarto()".

        //***********************************************************************
        //* Função "sairDoPrograma()"
        //***********************************************************************
        static bool sairDoPrograma(bool queroSair)
        {
            //* 01. Pedir confirmação.
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
            string respostaS = Console.ReadLine();
            //* 02. Processar a resposta (ENTER = 'N').
            char resposta = processaResposta(respostaS, 'N');
            //* 03. Devolver se quer sair.
            if (resposta == 's' || resposta == 'S')
                queroSair = true;

            return queroSair;

        } // Fim da função "sairDoPrograma()".

        //***********************************************************************
        //* Função "escolhaInvalida()"
        //***********************************************************************
        static void escolhaInvalida(int numOpcoes)
        {

            char ultimaOpcao = (char)('A' + numOpcoes - 1);


            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Escolha inválida!");
            Console.WriteLine($"As escolhas vão de A a {ultimaOpcao}!");
            pausa();

        } // Fim da função "escolhaInvalida()".

        //***********************************************************************
        //* Função "pausa()"
        //***********************************************************************
        static void pausa()
        {
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "pausa()".

        //***********************************************************************
        //* Função "despedida()"
        //***********************************************************************
        static void despedida()
        {
            Console.WriteLine("Obrigado por usar o programa.");
            Console.WriteLine("Volte sempre!");
        } // Fim da função "despedida()".

    } // Fim da classe "C180106_Pensao_V08_Fich_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap18_Streams".