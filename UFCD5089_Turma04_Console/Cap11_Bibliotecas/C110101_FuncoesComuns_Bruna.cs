//***************************************************************************
//* Capítulo 11 - Bibliotecas
//***************************************************************************
//* Funções comuns aos projetos.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap11_Bibliotecas
{
    internal class C110101_FuncoesComuns_Bruna
    {
        //***********************************************************************
        //* Função "mostraMenu()"
        //***********************************************************************
        public static void mostraMenu(string titulo, string[] opcoesMenu)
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
        public static char processaResposta(string resposta, char valorPredefinido)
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
        public static char obtemEscolha(char escolha, int numOpcoes)
        {
            char ultimaOpcao = (char)('A' + numOpcoes - 1);

            Console.Write($"Qual é a sua escolha (A-{ultimaOpcao}) [A]? ");
            string respostaEsc = Console.ReadLine();
            Console.WriteLine();
            escolha = processaResposta(respostaEsc, 'A');

            return escolha;
        } // Fim da função "obtemEscolha()".

        //***********************************************************************
        //* Função "sairDoPrograma()"
        //***********************************************************************
        public static bool sairDoPrograma(bool queroSair)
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
        public static void escolhaInvalida(int numOpcoes)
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
        public static void pausa()
        {
            Console.WriteLine();
            Console.Write("Prima em <ENTER> para continuar ... ");
            Console.ReadLine();
        } // Fim da função "pausa()".

        //***********************************************************************
        //* Função "despedida()"
        //***********************************************************************
        public static void despedida()
        {
            Console.WriteLine("Obrigado por usar o programa.");
            Console.WriteLine("Volte sempre!");
        } // Fim da função "despedida()".

    } // Fim da classe "C110101_FuncoesComuns_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap11_Bibliotecas".