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
//*     Versão 06: Criar uma estrutura de dados (struct) que caracteriza
//*                 o quarto, ou seja, uma representação digital de um
//*                 quarto da pensão com os seguintes campos:
//*                 - Estado do quarto;
//*                 - Nome do hóspede;
//*                 - Identificação do hóspede;
//*                 - Data de entrada (data de check-in).
//*
//*     Versão 07: Na operação de check-in, considerar a hipótese de o
//*                 cliente já ter reserva efetuada:
//*                 - Com reserva: pesquisar a reserva por nome ou
//*                   identificação do hóspede;
//*                 - Sem reserva: só é possível ocupar quartos livres.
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
//*         - "NomeHospede", "IDHospede", "DataCheckIn"
//*         - "respostaReserva" - se já tem reserva (S/N)
//*         - "respostaAPesquisar" - nome ou identificação a pesquisar
//*       Caixa Negra:
//*         - "quartos[,]" - representação digital da pensão
//*           com a dimensão 3 x 7 = 21 quartos (do tipo "Quarto").
//*         - "queroSair" - booleano que controla o fim do ciclo principal
//*           do programa.
//*         - "reservaEncontrada" - booleano que indica se a reserva
//*           foi encontrada.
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
using UFCD5089_Turma04_Console.Cap18_Streams.Cap_1802;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class C180203_Pensao_V10_St_Fich_EnD_Bruna
    {
        //***********************************************************************
        //* Definição da estrutura de dados - "Quarto".
        //***********************************************************************
        struct Quarto
        {
            public char Estado;
            public string NomeHospede;
            public string IDHospede;
            public string DataCheckIn;
        } // Fim da struct "Quarto".

        //***********************************************************************
        //* Função principal do programa "Main()"
        //***********************************************************************
        public static void MainC180203(string[] args)
        {
            // 01. Dados
            const int NUMANDARES = 3, NUMQUARTOSPORANDAR = 7;
            const char LIVRE = 'L', RESERVADO = 'R', OCUPADO = 'O';

            Quarto[,] quartos = new Quarto[NUMANDARES, NUMQUARTOSPORANDAR];

            // 02. Algoritmo
            quartos = inicializaPensao(quartos, LIVRE);
            quartos = CarregarQuartos(quartos);
            cicloPrincipal(quartos, LIVRE, RESERVADO, OCUPADO);

            despedida();

        } // Fim da função "Main()".

        //***********************************************************************
        //* Definição das Outras Funções do Programa
        //***********************************************************************

        //***********************************************************************
        //* Função "inicializaQuarto()"
        //***********************************************************************
        static Quarto inicializaQuarto(Quarto quarto, char estadoInicial)
        {
            quarto.Estado = estadoInicial;
            quarto.NomeHospede = "";
            quarto.IDHospede = "";
            quarto.DataCheckIn = "";

            return quarto;
        } // Fim da função "inicializaQuarto()".

        //***********************************************************************
        //* Função "inicializaPensao()"
        //***********************************************************************
        static Quarto[,] inicializaPensao(Quarto[,] quartos, char estadoInicial)
        {
            for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
            {
                for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                {
                    quartos[cAndar, cQuarto] =
                        inicializaQuarto(quartos[cAndar, cQuarto], estadoInicial);
                }
            }
            return quartos;
        } // Fim da função "inicializaPensao()".

        //***********************************************************************
        //* Função "cicloPrincipal()"
        //***********************************************************************
        static void cicloPrincipal(Quarto[,] quartos, char livre, char reservado,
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
                queroSair = processaEscolha(escolha, quartos,
                    livre, reservado, ocupado, NUMOPCOES,
                    queroSair);

            } while (!queroSair);

        } // Fim da função "cicloPrincipal()".

        //****************************************************
        //* Função "GuardarQuartos()"
        //****************************************************
        static void GuardarQuartos(Quarto[,] quartos)
        {

            string nomeFicheiro = "pensaoStEncriptado.txt";

            try
            {

                using (StreamWriter objEscrita =
                    new StreamWriter(nomeFicheiro))
                {

                    for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
                    {

                        for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                        {
                            string estado = quartos[cAndar, cQuarto].Estado.ToString();

                            string estadoEncriptado =
                                C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(estado);
                            string nomeHospedeEncriptado =
                                C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(quartos[cAndar, cQuarto].NomeHospede ?? "");
                            string idHospedeEncriptado =
                                C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(quartos[cAndar, cQuarto].IDHospede ?? "");
                            string dataCheckInEncriptada =
                                C180201_EncDes_CifraJulioCesar_Bruna.EncriptaCifraJulioCesar(quartos[cAndar, cQuarto].DataCheckIn ?? "");

                            objEscrita.WriteLine(estadoEncriptado);
                            objEscrita.WriteLine(nomeHospedeEncriptado);
                            objEscrita.WriteLine(idHospedeEncriptado);
                            objEscrita.WriteLine(dataCheckInEncriptada);
                        } // Fim do ciclo dos quartos em determinado andar.
                    } // Fim do ciclo "for" dos andares.
                } // Fim do "using".
            } // Fim do "try".
            catch (Exception ex)
            {
                Console.WriteLine($"Erro durante a escrita no ficheiro \"{nomeFicheiro}\"!");

            }


        } // Fim da função "GuardarQuartos()".


        //****************************************************
        //* Função "CarregarQuartos()"
        //****************************************************
        static Quarto[,] CarregarQuartos(Quarto[,] quartos)
        {

            string nomeFicheiro = "pensaoStEncriptado.txt";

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

                                string linhaEstado = objLeitura.ReadLine();
                                string linhaNomeH = objLeitura.ReadLine();
                                string linhaIDH = objLeitura.ReadLine();
                                string linhaDataCI = objLeitura.ReadLine();

                                if (linhaEstado != null)
                                {
                                    string estadoDes =
                                        C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaEstado);
                                    quartos[cAndar, cQuarto].Estado = estadoDes[0];

                                    string nomeHospedeDesencriptado =
                                        C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaNomeH ?? "");
                                    string idHospedeDesencriptado =
                                        C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaIDH ?? "");
                                    string dataCheckInDesencriptada =
                                        C180201_EncDes_CifraJulioCesar_Bruna.DesencriptaCifraJulioCesar(linhaDataCI ?? "");

                                    quartos[cAndar, cQuarto].NomeHospede = nomeHospedeDesencriptado;
                                    quartos[cAndar, cQuarto].IDHospede = idHospedeDesencriptado;
                                    quartos[cAndar, cQuarto].DataCheckIn = dataCheckInDesencriptada;
                                }

                            } // Fim do ciclo dos quartos em determinado andar.
                        } // Fim do ciclo "for" dos andares.
                    } // Fim do "using".
                } // Fim do "if".
            } // Fim do "try".
            catch (Exception e)
            {

                Console.WriteLine($"Erro durante a leitura do ficheiro \"{nomeFicheiro}\"!");
            }

            return quartos;
        } // Fim da função "CarregarQuartos()".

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
        static bool processaEscolha(char escolha, Quarto[,] quartos,
            char livre, char reservado, char ocupado, int numOpcoes, bool queroSair)
        {
            switch (escolha)
            {
                case 'a':
                case 'A':
                    listarQuartos(quartos, livre, reservado); break;
                case 'b':
                case 'B':
                    reservarQuarto(quartos, reservado, ocupado);
                    GuardarQuartos(quartos); break;
                case 'c':
                case 'C':
                    checkInQuarto(quartos, reservado, ocupado);
                    GuardarQuartos(quartos); break;
                case 'd':
                case 'D':
                    checkOutQuarto(quartos, livre);
                    GuardarQuartos(quartos); break;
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
        static void listarQuartos(Quarto[,] quartos, char livre, char reservado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Listagem dos quartos:");
            //* 01. Percorrer os andares.
            for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
            {
                Console.WriteLine($"- Andar {cAndar + 1}: ");
                //* 02. Percorrer os quartos do andar.
                for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                {
                    //* 03. Mostrar o estado do quarto (e dados do hóspede).
                    Console.Write($"   -> Quarto {cAndar + 1}.0{cQuarto + 1}: ");
                    if (quartos[cAndar, cQuarto].Estado == livre)
                        Console.WriteLine("livre.");
                    else if (quartos[cAndar, cQuarto].Estado == reservado)
                        Console.WriteLine("reservado: Sr./Sra. "
                            + quartos[cAndar, cQuarto].NomeHospede
                            + ", data de reserva: "
                            + quartos[cAndar, cQuarto].DataCheckIn + ".");
                    else
                        Console.WriteLine("ocupado: Sr./Sra. "
                            + quartos[cAndar, cQuarto].NomeHospede
                            + ", data de check-in: "
                            + quartos[cAndar, cQuarto].DataCheckIn + ".");
                } // Fim do ciclo "for" dos quartos num andar.
                pausa();
            } // Fim do ciclo "for" dos andares.

        } // Fim da função "listarQuartos()".

        //***********************************************************************
        //* Função "reservarQuarto()"
        //***********************************************************************
        static void reservarQuarto(Quarto[,] quartos, char reservado, char ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Reservar quarto:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + quartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + quartos.GetLength(1) + ")? ");
            string numQuartoS = Console.ReadLine();

            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numQuartoS))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numQuartoS))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numQuartoS, out numQuarto))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {
                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > quartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + quartos.GetLength(0) + "!!");
                }
                else if (numQuarto < 1 || numQuarto > quartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + quartos.GetLength(1) + "!!");
                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto não está LIVRE.
                    if (quartos[numAndar - 1, numQuarto - 1].Estado == reservado
                        || quartos[numAndar - 1, numQuarto - 1].Estado == ocupado)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "não está disponível!");
                    }
                    else // Quarto livre.
                    {
                        // 06. Pedir os dados da reserva.
                        Console.Write("Nome do hóspede: ");
                        quartos[numAndar - 1, numQuarto - 1].NomeHospede =
                            Console.ReadLine();

                        Console.Write("Identificação do hóspede: ");
                        quartos[numAndar - 1, numQuarto - 1].IDHospede =
                            Console.ReadLine();

                        Console.Write("Data de reserva (\"dd/MM/yyyy\"): ");
                        quartos[numAndar - 1, numQuarto - 1].DataCheckIn =
                            Console.ReadLine();

                        quartos[numAndar - 1, numQuarto - 1].Estado = reservado;
                        Console.WriteLine("Quarto reservado com sucesso!");
                    }

                } // else  // Valores válidos de andar e quarto.

            } // else  // Valores numéricos de numAndar e numQuarto.
            pausa();
        } // Fim da função "reservarQuarto()".

        //***********************************************************************
        //* Função "checkInQuarto()"
        //***********************************************************************
        static void checkInQuarto(Quarto[,] quartos, char reservado, char ocupado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Check-in do quarto:");

            // 01. Perguntar se já tem reserva (ENTER = 'N').
            Console.Write("Já tem reserva (S/N) [N]? ");
            string respostaReserva = Console.ReadLine();
            char temReserva = processaResposta(respostaReserva, 'N');

            // 02. Processar as duas hipóteses.
            if (temReserva == 's' || temReserva == 'S')
                checkInQuarto_ComReserva(quartos, reservado, ocupado);
            else
                checkInQuarto_SemReserva(quartos, reservado, ocupado);

        } // Fim da função "checkInQuarto()".

        //***********************************************************************
        //* Função "checkInQuarto_ComReserva()"
        //***********************************************************************
        static void checkInQuarto_ComReserva(Quarto[,] quartos, char reservado,
            char ocupado)
        {
            Console.WriteLine();
            Console.WriteLine("Check-in do quarto com reserva:");

            // 01. Pedir o nome ou a identificação a pesquisar.
            Console.Write("Qual o nome ou identificação do hóspede? ");
            string respostaAPesquisar = Console.ReadLine();

            bool reservaEncontrada = false;

            // 02. Procurar a reserva nos quartos por nome ou identificação.
            for (int cAndar = 0; cAndar < quartos.GetLength(0); cAndar++)
            {
                for (int cQuarto = 0; cQuarto < quartos.GetLength(1); cQuarto++)
                {
                    // 03. Pesquisa apenas nos quartos reservados.
                    if (quartos[cAndar, cQuarto].Estado == reservado)
                    {
                        if (quartos[cAndar, cQuarto].NomeHospede
                            .Equals(respostaAPesquisar, StringComparison.OrdinalIgnoreCase)
                            ||
                            quartos[cAndar, cQuarto].IDHospede
                            .Equals(respostaAPesquisar, StringComparison.OrdinalIgnoreCase)
                           )
                        {
                            reservaEncontrada = true;

                            // 04. Mostrar os dados da reserva.
                            Console.WriteLine();
                            Console.WriteLine("Reserva encontrada!!");
                            Console.WriteLine("Hóspede: "
                                + quartos[cAndar, cQuarto].NomeHospede + ".");
                            Console.WriteLine("Identificação do Hóspede: "
                                + quartos[cAndar, cQuarto].IDHospede + ".");
                            Console.WriteLine("Quarto: "
                                + (cAndar + 1) + ".0" + (cQuarto + 1) + ".");

                            // 05. Data de check-in = data atual do sistema.
                            DateTime agora = DateTime.Now;
                            quartos[cAndar, cQuarto].DataCheckIn =
                                agora.ToString("dd/MM/yyyy");

                            // 06. Alterar o estado do quarto.
                            quartos[cAndar, cQuarto].Estado = ocupado;
                            Console.WriteLine("Check-in efetuado com sucesso!");
                            pausa();

                            // Sai do ciclo "for" dos quartos.
                            break;

                        } // Fim do "if" da pesquisa por nome/identificação.

                    } // Fim do "if" dos quartos reservados.

                } // Fim do ciclo "for" dos quartos.

                // Se já encontrou, não é necessário procurar nos outros andares.
                if (reservaEncontrada)
                    break;

            } // Fim do ciclo "for" dos andares.

            // 07. Depois de procurar em todos os andares e respetivos quartos
            //     reservados, não encontrou reserva.
            if (!reservaEncontrada)
            {
                Console.WriteLine();
                Console.WriteLine("Reserva não encontrada para o nome "
                    + "ou identificação fornecida.");
                pausa();
            }

        } // Fim da função "checkInQuarto_ComReserva()".

        //***********************************************************************
        //* Função "checkInQuarto_SemReserva()"
        //***********************************************************************
        static void checkInQuarto_SemReserva(Quarto[,] quartos, char reservado,
            char ocupado)
        {
            Console.WriteLine();
            Console.WriteLine("Check-in do quarto sem reserva:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + quartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + quartos.GetLength(1) + ")? ");
            string numQuartoS = Console.ReadLine();

            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numQuartoS))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numQuartoS))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numQuartoS, out numQuarto))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {
                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > quartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + quartos.GetLength(0) + "!!");
                }
                else if (numQuarto < 1 || numQuarto > quartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + quartos.GetLength(1) + "!!");
                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto já está OCUPADO.
                    if (quartos[numAndar - 1, numQuarto - 1].Estado == ocupado)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "já está ocupado!");
                    } // 06. Verificar se o quarto já está RESERVADO.
                    else if (quartos[numAndar - 1, numQuarto - 1].Estado == reservado)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "já está reservado!");
                    }
                    else // Quarto livre.
                    {
                        // 07. Pedir os dados do hóspede.
                        Console.Write("Nome do hóspede: ");
                        quartos[numAndar - 1, numQuarto - 1].NomeHospede =
                            Console.ReadLine();

                        Console.Write("Identificação do hóspede: ");
                        quartos[numAndar - 1, numQuarto - 1].IDHospede =
                            Console.ReadLine();

                        // 08. Data de check-in = data atual do sistema.
                        DateTime agora = DateTime.Now;
                        quartos[numAndar - 1, numQuarto - 1].DataCheckIn =
                            agora.ToString("dd/MM/yyyy");

                        quartos[numAndar - 1, numQuarto - 1].Estado = ocupado;
                        Console.WriteLine("Quarto ocupado com sucesso!");
                    }

                } // else  // Valores válidos de andar e quarto.

            } // else  // Valores numéricos de numAndar e numQuarto.
            pausa();
        } // Fim da função "checkInQuarto_SemReserva()".

        //***********************************************************************
        //* Função "checkOutQuarto()"
        //***********************************************************************
        static void checkOutQuarto(Quarto[,] quartos, char livre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Check-out do quarto:");
            int numAndar = 0, numQuarto = 0;
            Console.Write("Qual é o andar a selecionar (1-"
                + quartos.GetLength(0) + ")? ");
            string numAndarS = Console.ReadLine();
            Console.Write("Nesse andar, qual o quarto a selecionar (1-"
                    + quartos.GetLength(1) + ")? ");
            string numQuartoS = Console.ReadLine();

            // 01. Verificar se as respostas foram vazias.
            if (string.IsNullOrEmpty(numAndarS) ||
                string.IsNullOrEmpty(numQuartoS))
            {
                string mensagem = "";

                if (string.IsNullOrEmpty(numAndarS))
                    mensagem = "Não escolheu um andar!\n";
                if (string.IsNullOrEmpty(numQuartoS))
                    mensagem += "Não escolheu um quarto!";
                Console.WriteLine(mensagem);
            } // 02. Resposta não vazia e não numérica - numAndar.
            else if (!int.TryParse(numAndarS, out numAndar))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de andar!");
            } // 03. Resposta não vazia e não numérica - numQuarto.
            else if (!int.TryParse(numQuartoS, out numQuarto))
            {
                Console.WriteLine("Não inseriu "
                    + "um valor numérico de quarto!");
            }
            else  // Valores numéricos de numAndar e numQuarto.
            {
                // 04. Verificar intervalo de valores válidos
                if (numAndar < 1 || numAndar > quartos.GetLength(0))
                {
                    Console.WriteLine("Valor inválido de andar!");
                    Console.WriteLine("Os valores de andares válidos "
                        + "vão de 1 a " + quartos.GetLength(0) + "!!");
                }
                else if (numQuarto < 1 || numQuarto > quartos.GetLength(1))
                {
                    Console.WriteLine("Valor inválido de quarto!");
                    Console.WriteLine("Os valores de quartos válidos "
                        + "vão de 1 a " + quartos.GetLength(1) + "!!");
                }
                else  // Valores válidos de andar e quarto.
                {
                    // 05. Verificar se o quarto já está LIVRE.
                    if (quartos[numAndar - 1, numQuarto - 1].Estado == livre)
                    {
                        Console.WriteLine("O quarto selecionado "
                            + "já está livre!");
                    }
                    else // Quarto reservado ou ocupado.
                    {
                        // 06. Libertar o quarto (limpa todos os campos).
                        quartos[numAndar - 1, numQuarto - 1] =
                            inicializaQuarto(quartos[numAndar - 1, numQuarto - 1], livre);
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

    } // Fim da classe "C180203_Pensao_V10_St_Fich_EnD_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap18_Streams".