using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class Cap180102_EscritaNumFicheiro_Acrescento_Bruna
    {

        //****************************************************
        //* Função Principal do Programa
        //****************************************************
        public static void MainC180102(string[] args)
        {

            // 01. Dados
            //     Declaração da cadeia de caracteres que guarda o nome
            //     do ficheiro.
            string nomeFicheiro = "";
            //     Declaração do objeto de escrita num ficheiro.
            StreamWriter objLigadoFicheiroOpE = null;

            // 02. Algoritmo

            // 02.01 Obter o nome do ficheiro.
            nomeFicheiro = pedeNomeFicheiro();

            // 02.02 Abrir o ficheiro para escrita
            objLigadoFicheiroOpE = abreFicheiroEsc(nomeFicheiro);

            // 02.03 Efetuar a operação de escrita e
            // 02.04 Fechar o ficheiro.

            if (objLigadoFicheiroOpE != null)
            {

                escreveNoFicheiro(objLigadoFicheiroOpE, nomeFicheiro);
                fechaFicheiro(objLigadoFicheiroOpE, nomeFicheiro);

            }
            else
            {

                Console.WriteLine("Não foi possivel abrir o ficheiro '"
                    + nomeFicheiro + "' escrita.");
            }

        } // Fim da função "Main()".


        //****************************************************
        //* Função "pedeNomeFicheiro()"
        //****************************************************
        public static string pedeNomeFicheiro()
        {

            // 01. Dados
            //     Declaração da variável que guarda o nome do ficheiro.
            string nomeFicheiro = "";


            // 02. Algoritmo
            bool haNome = false;

            do
            {

                Console.Write("Qual é o nome do ficheiro? ");
                nomeFicheiro = Console.ReadLine();

                if (nomeFicheiro.Length != 0) // Temos nome!
                {
                    haNome = true;
                }
                else
                {
                    Console.WriteLine("Não inseriu nome válido!");
                    Console.WriteLine();
                }

            } while (!haNome);

            return nomeFicheiro;
        } // Fim da função "pedeNomeFicheiro()".


        //****************************************************
        //* Função "abreFicheiroEsc()"
        //****************************************************
        public static StreamWriter abreFicheiroEsc(string nomeFicheiro)
        {

            bool append = true;

            try
            {
                StreamWriter objLigFicheiroOpE =
                    new StreamWriter(nomeFicheiro, append);

                Console.WriteLine("Ficheiro '" +
                    nomeFicheiro + "' foi aberto com sucesso!");
                return objLigFicheiroOpE;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro na abertura do ficheiro '"
                    + nomeFicheiro + "'!");

                return null;
            }

        } // Fim da função "abreFicheiroEsc()".


        //****************************************************
        //* Função "escreveNoFicheiro()"
        //****************************************************
        public static void escreveNoFicheiro(
            StreamWriter objf, string nomeFicheiro)
        {
            // 01. Dados
            string mensagem = "";
            bool haMensagem = false;


            // 02. Algoritmo
            try
            {
                do
                {
                    Console.Write("Qual o texto a escever? ");
                    mensagem = Console.ReadLine();

                    if (mensagem.Length != 0)
                    {
                        haMensagem = true;
                    }
                    else
                    {
                        Console.WriteLine("Não inseriu mensagem!");
                        Console.WriteLine();

                    }

                } while (!haMensagem);

                if (haMensagem)
                {

                    for (int letra = 0; letra < mensagem.Length; letra++)
                    {
                        objf.Write(mensagem[letra]);
                    }
                    //objf.Write('\n');
                    //objf.WriteLine();
                    //objf.Write(Environment.NewLine);
                    Console.WriteLine("Mensagem guardada com sucesso no ficheiro '"
                        + nomeFicheiro + "'!");
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Não foi possivel guardar a mensagem "
                    + "no ficheiro '" + nomeFicheiro + "'!");

            }

        } // Fim da função "escreveNoFicheiro()".


        //****************************************************
        //* Função "fechaFicheiro()"
        //****************************************************
        public static void fechaFicheiro(
            StreamWriter objf, string nomeFicheiro)
        {
            try
            {
                objf.Close();
            }
            catch (Exception e)
            {

                Console.WriteLine("Erro ao fechar o ficheiro '"
                    + nomeFicheiro + "'!");

            }

        } // Fim da função "fechaFicheiro()".


    } // Fim da classe "Cap180102_EscritaNumFicheiro_Acrescento_Bruna".
} // Fim do "namespace" "UFCD5089_Turma04_Console.Cap18_Streams".