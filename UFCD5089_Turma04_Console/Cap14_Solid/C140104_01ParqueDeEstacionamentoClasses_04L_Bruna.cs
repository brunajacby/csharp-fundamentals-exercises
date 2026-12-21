//**********************************************************************************************************
//* Capítulo 14 - Princípios de Design de Programação - Princípios SOLID
//**********************************************************************************************************
//* Parque com classes.
//**********************************************************************************************************
//* Enunciado do problema:
//*
//*     Faça um programa que permite gerir um parque de estacionamento
//*     com sete lugares. Para cada lugar deve guardar o estado de
//*     ocupação, a matrícula, a data de entrada e a hora de entrada.
//*     O programa deve apresentar um menu com as seguintes opções:
//*     A. Listar lugares.
//*     B. Ocupar lugar.
//*     C. Libertar lugar.
//*     D. Sair do programa.
//*
//**********************************************************************************************************
//* Classes:
//*
//*     Classe Lugar - representa as características do lugar de parque.
//*
//*     Classe ParqueService - Gestão dos lugares do parque.
//*
//*     Classe MenuService - Interface com o utilizador.
//*
//*                             pede                     Localizar
//*                             operação                 Lugar
//*  Utilizador --> MenuService ---------> ParqueService ----> Lugar
//*                 MostraMenu()           OcuparLugar()       Ocupar()
//*                 ObtemEscolha()         LibertarLugar()     Libertar()
//*                 ProcessaEscolha()      ListarLugares()     EstaLivre()
//*                 SairDoPrograma()                           EstaOcupado()
//*                 EscolhaInvalida()
//*                 Pausa()
//*                 - Leitura de dados.
//*                 - Apresentação de
//*                   mensagens.
//*
//**********************************************************************************************************
//* Versão 1.0
//*
//*     S - The Single Responsability Principle
//*         Princípio da Responsabilidade Única
//*
//*         Uma classe deve ter apenas uma única responsabilidade.
//*
//**********************************************************************************************************
//* Versão 2.0
//*
//*     D - The Dependency Inversion Principle
//*         Princípio da Inversão de Dependência
//*
//*         Dependa de uma abstração (interface)
//*         e não de uma implementação concreta (classe).
//*
//*     Antes:
//*         ParqueService2 parque = new ParqueService2(NUMLUGARES);
//*         MenuService2 menu = new MenuService2(parque);
//*
//*         A classe MenuService2 depende da classe ParqueService2.
//*
//*     Depois:
//*         IParqueService2 parque = new ParqueService2(NUMLUGARES);
//*         MenuService2 menu = new MenuService2(parque);
//*
//*                     Depende de                    Implementado por
//*         MenuService2 -----------> IParqueService2 ----------> ParqueService2
//*
//**********************************************************************************************************
//* Versão 3.0
//*
//*     O - The Open Closed Principle
//*         Princípio Aberto Fechado
//*
//*         Deve ser capaz de estender o comportamento de uma classe
//*         sem modificar essa classe.
//*
//*
//*         Como se pode estender o comportamento de uma classe?
//*         Através de:
//*         - Herança
//*         - implementação de interfaces
//*
//*              Interface IParqueService <------ MenuService
//*                   |                 |
//*                   | Implementação   |
//*                   V                 V
//*              ParqueService     ParqueServiceVIP
//*
//*
//*           Garantir que se pode estender o comportamento da classe
//*           "MenuService" sem modifica-la.
//*
//*     Antes:
//*         IParqueService3 parque = new ParqueService3(NUMLUGARES);
//*         MenuService3 menu = new MenuService3(parque);
//*
//*     Depois:
//*         IParqueService3 parque = new ParqueServiceVIP3(NUMLUGARES);
//*         MenuService3 menu = new MenuService3(parque);
//*
//**********************************************************************************************************
//* Versão 4.0
//*
//*     L - The Liskov Substitution Principle
//*         O Princípio de Substituição de Liskov
//*
//*         As classes derivadas devem poder substituir as classes de base
//*         sem quebrar o seu comportamento.
//*
//*         Um objeto da classe derivada deve poder substituir um objeto
//*         da classe de base.
//*
//*              Interface IParqueService
//*                   |                 |
//*                   | Implementação   |
//*                   V                 V
//*              ParqueService     ParqueServiceVIP
//*                   |
//*                   | Herança
//*                   V
//*              ParqueServiceEmpresa
//*
//*     Antes:
//*
//*         IParqueService parque = new ParqueServiceVIP(NUMLUGARES);
//*         MenuService    menu   = new MenuService(parque);
//*
//*     Depois:
//*
//*         IParqueService parque = new ParqueServiceEmpresa(NUMLUGARES);
//*         MenuService    menu   = new MenuService(parque);
//*
//*     Qualquer função da classe derivada não deve violar o contrato
//*     da classe de base.
//*
//*     Interface (contrato) --> Parque Service ( implemente as funções).
//*     da classe base.
//*
//*     A classe derivada pode fazer o override a essas funções,
//*     mas não se pode recusar a sua execução ou cumprimento do contrato.
//*  
//*
//**********************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap14_SOLID
{

    //***********************************************************************
    //* Classe "Lugar4"
    //***********************************************************************

    class Lugar4
    {

        //*******************************************************************
        //* 01. Dados
        //* 01.01 Constantes
        //*******************************************************************
        public const int LIVRE = 0;
        public const int OCUPADO = 1;

        //*******************************************************************
        //* 01.02 Campos ou atributos
        //*******************************************************************
        private int estado;
        private string matricula;
        private string dataEntrada;
        private string horaEntrada;

        //*******************************************************************
        //* 02. Propriedades
        //*******************************************************************
        public int Estado
        {
            get
            {
                return estado;
            }
        }

        public string Matricula
        {
            get
            {
                return matricula;
            }
        }

        public string DataEntrada
        {
            get
            {
                return dataEntrada;
            }
        }

        public string HoraEntrada
        {
            get
            {
                return horaEntrada;
            }
        }

        //*******************************************************************
        //* 03. Métodos
        //* 03.01 Construtor
        //*******************************************************************
        public Lugar4()
        {
            estado = LIVRE;
            matricula = "";
            dataEntrada = "";
            horaEntrada = "";
        } // Fim da função "Lugar4()".

        //*******************************************************************
        //* 03.02 Métodos de Teste de Estado
        //*******************************************************************
        public bool EstaLivre()
        {
            return estado == LIVRE;
        }

        public bool EstaOcupado()
        {
            return estado == OCUPADO;
        }

        //*******************************************************************
        //* 03.03 Métodos de Operações que se podem
        //*       efetuar num lugar.
        //*******************************************************************
        public bool Ocupar(string matricula)
        {

            if (EstaOcupado())
            {
                return false;
            }

            // Guarda a matrícula.
            this.matricula = matricula;

            // Obter data e hora atuais
            DateTime agora = DateTime.Now;

            this.dataEntrada = agora.ToString("dd/MM/yyyy");
            this.horaEntrada = agora.ToString("HH:mm:ss");

            // Atualizar o estado
            estado = OCUPADO;

            return true;

        } // Fim do "Ocupar()".

        public bool Libertar()
        {

            if (EstaLivre())
            {
                return false;
            }

            // Limpar os dados do lugar
            this.matricula = "";
            this.dataEntrada = "";
            this.horaEntrada = "";

            // Atualizar o estado
            estado = LIVRE;

            return true;

        } // Fim do "Libertar()".

    } // Fim da classe "Lugar4".


    //***********************************************************************
    //* Interface "IParqueService4"
    //***********************************************************************
    interface IParqueService4
    {
        int ObterNumeroLugares { get; }

        Lugar4[] ObterLugares();

        Lugar4 ObterLugar(int indice);

        bool OcuparLugar(int numLugar, string matricula);

        bool LibertarLugar(int numLugar);

    } // Fim da interface "IParqueService4".


    //***********************************************************************
    //* Classe "ParqueService4"
    //***********************************************************************
    class ParqueService4 : IParqueService4
    {
        // 01. Dados
        //     Declaração de um vetor de objetos da classe Lugar4
        public Lugar4[] lugares;

        // 02. Propriedades
        public int ObterNumeroLugares
        {

            get
            {
                return lugares.Length;

            }
        }

        // 03. Métodos
        // 03.01 Construtor
        public ParqueService4(int numLugares)
        {
            lugares = new Lugar4[numLugares];

            for (int contaLugar = 0; contaLugar < numLugares; contaLugar++)
            {
                lugares[contaLugar] = new Lugar4();
            }

        } // Fim do construtor.

        // 03.02 Operações de Gestão dos lugares

        public Lugar4[] ObterLugares()
        {
            return lugares;

        }

        // "virtual" para permitir o override na classe filha.
        public virtual Lugar4 ObterLugar(int indice)
        {
            return lugares[indice];

        }

        public bool OcuparLugar(int numLugar, string matricula)
        {

            if (numLugar < 1 || numLugar > lugares.Length)
            {
                return false;
            }

            return lugares[numLugar - 1].Ocupar(matricula);

        }

        public bool LibertarLugar(int numLugar)
        {

            if (numLugar < 1 || numLugar > lugares.Length)
            {
                return false;
            }

            return lugares[numLugar - 1].Libertar();

        }

    } // Fim da classe "ParqueService4".


    //***********************************************************************
    //* Classe "ParqueServiceEmpresa4"
    //*  - Classe derivada (filha) do ParqueService4 (herança).
    //***********************************************************************
    class ParqueServiceEmpresa4 : ParqueService4
    {
        // 01. Propriedades
        //     Serviços extra para o parque empresarial.
        public bool SeguroExtra { get; set; }

        public bool ServicoMecanica { get; set; }

        // 02. Métodos
        // 02.01 Construtor
        //       O número de lugares vem da classe de base.
        public ParqueServiceEmpresa4(int numLugares) : base(numLugares)
        {
            SeguroExtra = true;
            ServicoMecanica = true;

        } // Fim do construtor.

        // 02.02 Override de uma função herdada da classe mãe.
        //       Pode-se fazer o override (acrescentar ou melhorar
        //       funcionalidade), mas não se pode recusar a cumprir
        //       o contrato da classe de base.
        public override Lugar4 ObterLugar(int indice)
        {
            Console.WriteLine("Obter lugar empresarial.");

            return lugares[indice];

            // Isto violaria o Princípio de Substituição de Liskov,
            // porque recusa cumprir o contrato:
            // throw new Exception();

        } // Fim da função "ObterLugar()".

    } // Fim da classe "ParqueServiceEmpresa4".


    //***********************************************************************
    //* Classe "ParqueServiceVIP4"
    //***********************************************************************
    class ParqueServiceVIP4 : IParqueService4
    {
        // 01. Dados
        //     Declaração de um vetor de objetos da classe Lugar4
        private Lugar4[] lugares;

        // 02. Propriedades
        public int ObterNumeroLugares
        {

            get
            {
                return lugares.Length;

            }
        }

        // 03. Métodos
        // 03.01 Construtor
        public ParqueServiceVIP4(int numLugares)
        {
            lugares = new Lugar4[numLugares];

            for (int contaLugar = 0; contaLugar < numLugares; contaLugar++)
            {
                lugares[contaLugar] = new Lugar4();
            }

        } // Fim do construtor.

        // 03.02 Operações de Gestão dos lugares

        public Lugar4[] ObterLugares()
        {
            return lugares;

        }

        public Lugar4 ObterLugar(int indice)
        {
            return lugares[indice];

        }

        public bool OcuparLugar(int numLugar, string matricula)
        {

            if (numLugar < 1 || numLugar > lugares.Length)
            {
                return false;
            }

            return lugares[numLugar - 1].Ocupar(matricula);

        }

        public bool LibertarLugar(int numLugar)
        {

            if (numLugar < 1 || numLugar > lugares.Length)
            {
                return false;
            }

            return lugares[numLugar - 1].Libertar();

        }

    } // Fim da classe "ParqueServiceVIP4".


    //***********************************************************************
    //* Classe "MenuService4"
    //*  - Interface com o Utilizador
    //***********************************************************************
    class MenuService4
    {
        // 01. Dados

        private const int NUMOPCOES = 4;
        private const string TITULO = "*            Parque Gest            *";

        //     Declaração do objeto "parque".
        private IParqueService4 parque;

        // 02. Métodos
        // 02.01 Construtor
        //       Injeção de dependência.
        public MenuService4(IParqueService4 parqueArg)
        {

            this.parque = parqueArg;

        }

        // 02.02 Função do CicloPrincipal()
        public void CicloPrincipal()
        {

            // 01. Dados Locais da função
            bool queroSair = false;
            char escolha = '\0';
            string[] opcoesMenu = new string[NUMOPCOES];

            // 02. Algoritmo
            opcoesMenu = InicializaMenu(opcoesMenu);
            do
            {
                MostraMenu(TITULO, opcoesMenu);
                escolha = ObtemEscolha(escolha);
                queroSair = ProcessaEscolha(
                    escolha, NUMOPCOES, queroSair);

            } while (!queroSair);

        } // Fim do "Ciclo Principal()".


        //*******************************************************************
        //* Função "inicializaMenu()"
        //*******************************************************************
        string[] InicializaMenu(string[] opcoesMenu)
        {

            opcoesMenu[0] = "*     A. Listar lugares.            *";
            opcoesMenu[1] = "*     B. Ocupar lugar.              *";
            opcoesMenu[2] = "*     C. Libertar lugar.            *";
            opcoesMenu[3] = "*     D. Sair do Programa.          *";

            return opcoesMenu;

        } // Fim da função "inicializaMenu()".


        //*******************************************************************
        //* Função "mostraMenu()"
        //*******************************************************************
        void MostraMenu(string titulo, string[] opcoesMenu)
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


        //*******************************************************************
        //* Função "processaResposta()"
        //*******************************************************************
        char ProcessaResposta(string resposta, char valorPredefinido)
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


        //*******************************************************************
        //* Função "obtemEscolha()"
        //*******************************************************************
        char ObtemEscolha(char escolha)
        {
            Console.Write("Qual é a sua escolha (A-D) [A]? ");
            string respostaEsc = Console.ReadLine();
            Console.WriteLine();
            escolha = ProcessaResposta(respostaEsc, 'A');

            return escolha;
        } // Fim da função "obtemEscolha()".


        //*******************************************************************
        //* Função "processaEscolha()"
        //*******************************************************************
        bool ProcessaEscolha(char escolha, int numOpcoes, bool queroSair)
        {

            switch (escolha)
            {
                case 'a':
                case 'A': // Listar Lugares.
                    { ListarLugares(); break; }
                case 'b':
                case 'B': // Ocupar lugar.
                    {

                        OcuparLugar();
                        break;
                    }
                case 'c':
                case 'C':// Libertar lugar.
                    {

                        LibertarLugar();
                        break;
                    }
                case 'd':
                case 'D':// Sair do programa.
                    {

                        queroSair = SairDoPrograma(queroSair);
                        break;
                    }
                default:
                    { EscolhaInvalida(numOpcoes); break; }
            } // Fim do "switch".

            return queroSair;

        } // Fim da função "processaEscolha()".


        //*******************************************************************
        //* Função "ListarLugares()"
        //*******************************************************************
        private void ListarLugares()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Listagem de lugares");
            Console.WriteLine();

            for (int contaLugar = 0; contaLugar < parque.ObterNumeroLugares;
                contaLugar++)
            {
                Console.Write($" -> Lugar {contaLugar + 1}: ");
                if (parque.ObterLugar(contaLugar).EstaLivre())
                {
                    Console.WriteLine("livre.");
                }
                else
                {
                    Console.Write("ocupado: ");
                    Console.Write($"Matrícula: {parque.ObterLugar(contaLugar).Matricula}, ");
                    Console.Write($"Data de entrada: {parque.ObterLugar(contaLugar).DataEntrada}, ");
                    Console.Write($"Hora de entrada: {parque.ObterLugar(contaLugar).HoraEntrada}.");
                    Console.WriteLine();
                }
            }
            Pausa();

        } // Fim da função "ListarLugares()".


        //*******************************************************************
        //* Função "OcuparLugar()"
        //*******************************************************************
        private void OcuparLugar()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Marcação de um lugar:");
            Console.Write("Qual é o lugar a ocupar (1-"
                + parque.ObterNumeroLugares + ")? ");
            string entradaLugar = Console.ReadLine();
            int numLugar = 0;

            // Verificar se a resposta está vazia.
            if (string.IsNullOrEmpty(entradaLugar))
            {
                Console.WriteLine("Não escolheu qualquer lugar!");
                Pausa();
                return;
            }
            if (!int.TryParse(entradaLugar, out numLugar))
            {
                Console.WriteLine("Não inseriu valor numérico!");
                Pausa();
                return;
            }
            if (numLugar < 1 || numLugar > parque.ObterNumeroLugares)
            {
                Console.WriteLine("Valor indicado fora da gama "
                    + "permitida!");
                Console.WriteLine("Os lugares válidos vão de 1 até "
                    + parque.ObterNumeroLugares + "!");
                Pausa();
                return;
            }
            if (parque.ObterLugar(numLugar - 1).EstaOcupado())
            {
                Console.WriteLine("Lugar já está ocupado!");
                Pausa();
                return;
            }

            Console.Write("Matrícula: ");
            string matricula = Console.ReadLine();

            if (string.IsNullOrEmpty(matricula))
            {
                Console.WriteLine("Não inseriu matrícula!");
                Pausa();
                return;
            }

            parque.OcuparLugar(numLugar, matricula);
            Console.WriteLine("Lugar ocupado com sucesso!");
            Pausa();

        } // Fim da função "OcuparLugar()".


        //*******************************************************************
        //* Função "LibertarLugar()"
        //*******************************************************************
        private void LibertarLugar()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Libertação de um lugar:");
            Console.Write("Qual é o lugar a libertar (1-"
                + parque.ObterNumeroLugares + ")? ");
            string entradaLugar = Console.ReadLine();
            int numLugar = 0;

            // Verificar se a resposta está vazia.
            if (string.IsNullOrEmpty(entradaLugar))
            {
                Console.WriteLine("Não escolheu qualquer lugar!");
                Pausa();
                return;
            }
            if (!int.TryParse(entradaLugar, out numLugar))
            {
                Console.WriteLine("Não inseriu valor numérico!");
                Pausa();
                return;
            }
            if (numLugar < 1 || numLugar > parque.ObterNumeroLugares)
            {
                Console.WriteLine("Valor indicado fora da gama "
                    + "permitida!");
                Console.WriteLine("Os lugares válidos vão de 1 até "
                    + parque.ObterNumeroLugares + "!");
                Pausa();
                return;
            }
            if (parque.ObterLugar(numLugar - 1).EstaLivre())
            {
                Console.WriteLine("Lugar já está livre!");
                Pausa();
                return;
            }

            parque.LibertarLugar(numLugar);
            Console.WriteLine("Lugar libertado com sucesso!");
            Pausa();

        } // Fim da função "LibertarLugar()".


        //*******************************************************************
        //* Função "sairDoPrograma()"
        //*******************************************************************
        bool SairDoPrograma(bool queroSair)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
            string respostaS = Console.ReadLine();
            char resposta = ProcessaResposta(respostaS, 'N');

            if (resposta == 's' || resposta == 'S')
                queroSair = true;

            return queroSair;

        } // Fim da função "sairDoPrograma()".


        //*******************************************************************
        //* Função "escolhaInvalida()"
        //*******************************************************************
        void EscolhaInvalida(int numOpcoes)
        {

            char ultimaOpcao = (char)('A' + numOpcoes - 1);


            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Escolha inválida!");
            Console.WriteLine($"As escolhas vão de A a {ultimaOpcao}!");
            Pausa();

        } // Fim da função "escolhaInvalida()".


        //*******************************************************************
        //* Função "pausa()"
        //*******************************************************************
        void Pausa()
        {

            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "pausa()".


    } // Fim da classe "MenuService4".


    //***********************************************************************
    //* Classe Principal do Programa
    //* Classe "C140104_01ParqueDeEstacionamentoClasses_04L_Bruna"
    //***********************************************************************
    internal class C140104_01ParqueDeEstacionamentoClasses_04L_Bruna
    {

        //*******************************************************************
        //* Função Principal do Programa
        //*******************************************************************
        public static void MainC140104(string[] args)
        {
            const int NUMLUGARES = 7;

            // Liskov:
            // um objeto da classe derivada deve poder substituir
            //  um objeto da classe de base.
            IParqueService4 parque = new ParqueServiceEmpresa4(NUMLUGARES);

            // Injeção de dependência.
            MenuService4 menu = new MenuService4(parque);

            menu.CicloPrincipal();

            Despedida();
        } // Fim da função "Main()".

        //*******************************************************************
        //* Função "despedida()"
        //*******************************************************************
        static void Despedida()
        {

            Console.WriteLine("Obrigado por ter usado o programa!");
            Console.WriteLine("Volte sempre!");

        } // Fim da função "despedida()".


    } // Fim da classe "C140104_01ParqueDeEstacionamentoClasses_04L_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap14_SOLID".