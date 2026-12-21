using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class C180103_LeituraDeFicheiro_Bruna
    {

        //****************************************************
        //* Função Principal do Programa
        //****************************************************
        public static void MainC180103(string[] args)
        {

            // 01. Dados
            //     Declaração da cadeia de caracteres que guarda o nome
            //     do ficheiro.
            string nomeFicheiro = "";
            //     Declaração do objeto de escrita num ficheiro.
            StreamReader objLigadoFicheiroOpL = null;

            // 02. Algoritmo

            // 02.01 Obter o nome do ficheiro.
            nomeFicheiro = PedeNomeFicheiro();

            // 02.02 Abrir o ficheiro para escrita
            objLigadoFicheiroOpL = AbreFicheiroLer(nomeFicheiro);

            // 02.03 Efetuar a operação de escrita e
            // 02.04 Fechar o ficheiro.

            if (objLigadoFicheiroOpL != null)
            {

                LeOFicheiro(objLigadoFicheiroOpL, nomeFicheiro);
                FechaFicheiro(objLigadoFicheiroOpL, nomeFicheiro);

            }
            else
            {

                Console.WriteLine("Não foi possivel abrir o ficheiro '"
                    + nomeFicheiro + "' para leitura.");
            }

        } // Fim da função "Main()".


        //****************************************************
        //* Função "PedeNomeFicheiro()"
        //****************************************************
        public static string PedeNomeFicheiro()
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
        //* Função "AbreFicheiroLer()"
        //****************************************************
        public static StreamReader AbreFicheiroLer(string nomeFicheiro)
        {

            try
            {
                StreamReader objLer =
                    new StreamReader(nomeFicheiro);

                Console.WriteLine($"Ficheiro \"{nomeFicheiro}\" aberto com sucesso!");
                return objLer;
            }
            catch (Exception e)
            {

                Console.WriteLine($"Não foi possivel abrir o ficheiro \"{nomeFicheiro}\" para "
                    + "leitura!");
                return null;


            }

        } // Fim da função "abreFicheiroLer()".


        //****************************************************
        //* Função "LeOFicheiro()"
        //****************************************************
        public static void LeOFicheiro(StreamReader objLeitura, string nomeFicheiro)
        {

            // 01. Dados
            bool FimDoFicheiro = false;
            int caractere = 0;
            int contaCaractere = 0;


            // 02. Algoritmo
            Console.WriteLine("-> Dados lidos do ficheiro.");

            try
            {
                while (!FimDoFicheiro)
                {
                    caractere = objLeitura.Read();

                    if (caractere == -1)
                    {
                        FimDoFicheiro = true;
                    }
                    else
                    {
                        Console.Write((char)caractere);

                    }
                    contaCaractere++;
                }
                if (contaCaractere > 2)
                {
                    Console.Write($"\nForam lidos {contaCaractere - 2} caracteres, ");
                    Console.WriteLine($"no ficheiro \"{nomeFicheiro}\".");

                }
                else
                {
                    Console.WriteLine($"O ficheiro \"{nomeFicheiro}\" está vazio!");
                }


            }
            catch (Exception e)
            {

                Console.WriteLine($"Erro na leitura do ficheiro \"{nomeFicheiro}\"!");

            }


        } // Fim da função "LeOFicheiro".


        //****************************************************
        //* Função "FechaFicheiro()"
        //****************************************************
        public static void FechaFicheiro(
            StreamReader objf, string nomeFicheiro)
        {
            try
            {
                objf.Close();
            }
            catch (Exception e)
            {

                Console.WriteLine("Erro ao fechar o ficheiro \""
                    + nomeFicheiro + "\"!");

            }

        } // Fim da função "fechaFicheiro()".


    } // Fim da classe "Cap180103_LeituraDeFicheiro_Bruna".
} // Fim do "namespace" "UFCD5089_Turma04_Console.Cap18_Streams".