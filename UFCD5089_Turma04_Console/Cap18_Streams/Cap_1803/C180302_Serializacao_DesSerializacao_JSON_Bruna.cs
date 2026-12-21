//***************************************************************************
//* Capítulo 18 - Streams
//***************************************************************************
//*
//* Gravação em Ficheiro
//*                     serialização
//*   Objeto            ------------> Ficheiro
//*   Lista de objetos
//*
//* Leitura do ficheiro
//*
//*                  des-serialização
//*    Ficheiro ------------------> Objeto, Lista de Objetos
//*
//* Formatos de Serialização:
//* - XML  - Seguro
//* - JSON - Performance
//***************************************************************************
//* Soluções JSON:
//*    01) System.Text.Json
//*        -> Para Instalar:
//*          Menu Tools -> NuGet Package Manager
//*                        -> Package Manager Console:
//*                           Install-Package System.Text.Json
//*                        -> Manage NuGet Packages for Solution ...
//*                           Separador "Browse"
//*                           Caixa de pesquisa: System.Text.Json
//*
//*    02) Newtonsoft.Json
//*        -> Para Instalar:
//*          Menu Tools -> NuGet Package Manager
//*                        -> Package Manager Console:
//*                           Install-Package Newtonsoft.Json
//*                        -> Manage NuGet Packages for Solution ...
//*                           Separador "Browse"
//*                           Caixa de pesquisa: Newtonsoft.Json
//*
//* Comparação:
//*        Performance: System.Text.Json
//*        Facilidade de utilização, compatibilidade, funcionalidades:
//*           -> Newtonsoft.Json
//*
//***************************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    //***********************************************************
    //* Classe "Empregado02"
    //***********************************************************
    public class Empregado02
    {

        // 01. Dados da classe
        [JsonPropertyName("Id")]
        public int Id { get; set; }

        [JsonPropertyName("Name")]
        public string Nome { get; set; }

        [JsonPropertyName("Departamento")]
        public string Departamento { get; set; }


        // 02. Funções ou métodos

        // 02.01 Construtores
        public Empregado02()
        {
            Id = 0; Nome = ""; Departamento = "";
        }

        public Empregado02(int id, string nome, string departamento)
        {
            Id = id; Nome = nome; Departamento = departamento;
        }

        // 02.02 Função "ToString()"
        public override string ToString()
        {

            return "Id = " + Id
                + ", Nome = " + Nome
                + ", Departamento " + Departamento + ".";

        }


    } // Fim da classe "Empregado02".

    //***********************************************************
    //* Classe "C180302_Serializacao_DesSerializacao_JSON_Bruna"
    //***********************************************************
    internal class C180302_Serializacao_DesSerializacao_JSON_Bruna
    {

        // 01. Dados
        // 01.01 Lista de objetos da Classe "Empregado02".
        private static List<Empregado02> empregados02 =
            new List<Empregado02>();

        // 01.02 Configuração do processo de serialização JSON
        //       através do objeto "_options".
        private static readonly JsonSerializerOptions _options =
            new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

        // 01.03 Nome do ficheiro
        public static string NomeDoFicheiro { get; set; }


        // 02. Métodos ou funções

        //***********************************************************
        //* Função Principal do Programa
        //***********************************************************
        public static void MainC180302(string[] args)
        {

            ////////////////////////////////////////////////////
            // 01. Guardar num ficheiro uma lista de objetos
            //     da classe "Empregado02" serializados
            //     como cadeias de caracteres ("strings").
            ////////////////////////////////////////////////////
            Console.WriteLine("01. Gravação de Lista de Objetos como "
                + "uma 'string' JSON.");
            try
            {
                empregados02.Add(
                    new Empregado02(1, "Bianca Lopes", "Informática")
                    );

                empregados02.Add(
                    new Empregado02(2, "Carla Nunes", "Pós-venda")
                    );

                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON01.json";

                if (GuardaListaFicheiroStringII(NomeDoFicheiro, empregados02))
                {
                    Console.WriteLine("Lista de objetos gravada com "
                        + $"sucesso no ficheiro {NomeDoFicheiro}.");
                }
                else
                {
                    Console.WriteLine("Dados da lista não foram gravados " +
                        $"com sucesso no ficheiro {NomeDoFicheiro}!");
                }


            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Gravação da lista de objetos concluída!");

            }
            Console.WriteLine();


            ////////////////////////////////////////////////////
            // 02. Guardar num ficheiro uma lista de objetos
            //     da classe "Empregado02" serializados
            //     como array ou vetor de "bytes" (byte[]).
            ////////////////////////////////////////////////////
            Console.WriteLine("02. Gravação de Lista de Objetos como "
                + "'byte[]' JSON.");
            try
            {
                empregados02.Add(
                    new Empregado02(3, "Ana Moreira", "Informática")
                    );

                empregados02.Add(
                    new Empregado02(4, "João Gustavo", "Pós-venda")
                    );

                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON02.json";

                if (GuardaListaFicheiroBin(NomeDoFicheiro, empregados02))
                {
                    Console.WriteLine("Lista de objetos gravada com "
                        + $"sucesso no ficheiro {NomeDoFicheiro}.");
                }
                else
                {
                    Console.WriteLine("Dados da lista não foram gravados " +
                        $"com sucesso no ficheiro {NomeDoFicheiro}!");
                }


            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Gravação da lista de objetos concluída!");

            }
            Console.WriteLine();

            ////////////////////////////////////////////////////
            // 03. Leitura dos dados de uma lista de objetos
            //     da classe "Empregado02" a partir de um
            //     ficheiro após a des-serialização,
            //     como cadeia de caracteres.
            ////////////////////////////////////////////////////
            Console.WriteLine("03. Leitura da Lista de Objetos como "
                + "'string'.");
            try
            {
                List<Empregado02> empregadosLidos =
                    new List<Empregado02>();

                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON02.json";

                empregadosLidos = LeFicheiroString(NomeDoFicheiro);

                if (empregadosLidos != null)
                {
                    Console.WriteLine("Listagem dos dados lidos:");
                    foreach (Empregado02 empregado in empregadosLidos)
                    {
                        Console.WriteLine(empregado.ToString());
                    }

                }
                else
                {
                    Console.WriteLine("Impossível ler lista de objetos");

                }


            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {

                Console.WriteLine("Leitura da lista de objetos concluída!");

            }
            Console.WriteLine();

            ////////////////////////////////////////////////////
            // 04. Leitura dos dados de uma lista de objetos
            //     da classe "Empregado02" a partir de um
            //     ficheiro após a des-serialização,
            //     como "array" de bytes.
            ////////////////////////////////////////////////////
            Console.WriteLine("04. Leitura da Lista de Objetos como "
                + "'array' de 'bytes'.");
            try
            {
                List<Empregado02> empregadosLidos =
                    new List<Empregado02>();

                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON02.json";

                empregadosLidos = LeFicheiroBytes(NomeDoFicheiro);

                if (empregadosLidos != null)
                {
                    Console.WriteLine("Listagem dos dados lidos:");
                    foreach (Empregado02 empregado in empregadosLidos)
                    {
                        Console.WriteLine(empregado.ToString());
                    }

                }
                else
                {
                    Console.WriteLine("Impossível ler lista de objetos");

                }


            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {

                Console.WriteLine("Leitura da lista de objetos concluída!");

            }
            Console.WriteLine();

        } // Fim da função "Main()".


        //***********************************************************
        //* Função Serializadora I "JsonSerializationString()"
        //***********************************************************
        //* Devolve dados serializados numa cadeia de caracteres.
        //***********************************************************
        public static string JsonSerializationString(
            List<Empregado02> empregados02)
        {

            // Devolve a lista de objetos da classe "Empregados02"
            // serializada como uma cadeia de caracteres
            return System.Text.Json.JsonSerializer.Serialize(
                empregados02);

        } // Fim da função serializadora "JsonSerializationString()".


        //***********************************************************
        //* Função Serializadora II "JsonSerializationBin()"
        //***********************************************************
        //* Devolve dados serializados numa cadeia de caracteres,
        //* a partir de um array ou vetor de "bytes" (byte[]).
        //***********************************************************
        public static string JsonSerializationBin(
            List<Empregado02> empregados02)
        {

            var dadosSerializadosJSON =
                System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
                    empregados02, _options);

            // dadosSerializadosJSON - tipo "byte[]".

            return System.Text.Encoding.UTF8.GetString(dadosSerializadosJSON);


        } // Fim da função serializadora "JsonSerializationBin()".


        //***********************************************************
        //* Função "GuardaListaFicheiroString()"
        //***********************************************************
        public static bool GuardaListaFicheiroString(
            string nomeDoFicheiro, List<Empregado02> empregados02)
        {
            try
            {
                // 01. Serialização da lista de objetos
                //     da classe "Empregado02" através
                //     de uma função serializadora que
                //     devolve uma 'string'.
                var dadosSerializadosJSON =
                    JsonSerializationString(empregados02);


                // 02. Gravação dos dados serializados
                //     num ficheiro.
                //     Solução 01: criar um objeto escritor
                //     de texto com ligação a um ficheiro.
                using (
                    TextWriter objEscritorTexto =
                    new StreamWriter(nomeDoFicheiro)
                    )
                {
                    // 03. Escrita dos dados serializados
                    //     no ficheiro
                    objEscritorTexto.Write(dadosSerializadosJSON);

                    // 04. Fechar a ligação ao ficheiro
                    objEscritorTexto.Close();
                }

                return true;
            }
            catch (Exception ex)
            {

                return false;

            }

        } // Fim da função "GuardaListaFicheiroString()".


        //***********************************************************
        //* Função "GuardaListaFicheiroStringII()"
        //***********************************************************
        public static bool GuardaListaFicheiroStringII(
            string nomeDoFicheiro, List<Empregado02> empregados02)
        {
            try
            {
                // 01. Serialização da lista de objetos
                //     da classe "Empregado02" através
                //     de uma função serializadora que
                //     devolve uma 'string'.
                var dadosSerializadosJSON =
                    JsonSerializationString(empregados02);



                // 02. Gravação dos dados serializados
                //     num ficheiro.
                //     Solução 02: gravação direta no ficheiro
                File.WriteAllText(NomeDoFicheiro, dadosSerializadosJSON);

                return true;
            }
            catch (Exception ex)
            {

                return false;

            }

        } // Fim da função "GuardaListaFicheiroStringII()".


        //***********************************************************
        //* Função "GuardaListaFicheiroBin()"
        //***********************************************************
        public static bool GuardaListaFicheiroBin(
            string nomeDoFicheiro, List<Empregado02> empregados02)
        {

            try
            {
                // 01. Serialização da lista de objetos
                //     da classe "Empregado02" através
                //     de uma função serializadora que
                //     devolve vetor de "bytes".
                var dadosSerializadosJSON =
                    JsonSerializationBin(empregados02);

                // dadosSerializadosJSON -> tipo string


                // 02. Gravação dos dados serializados
                //     num ficheiro.
                //     Solução 01: criar um objeto escritor
                //     de texto com ligação a um ficheiro.
                using (
                    TextWriter objEscritorTexto =
                    new StreamWriter(nomeDoFicheiro)
                    )
                {
                    // 03. Escrita dos dados serializados
                    //     no ficheiro
                    objEscritorTexto.Write(dadosSerializadosJSON);

                    // 04. Fechar a ligação ao ficheiro
                    objEscritorTexto.Close();
                }


                return true;
            }
            catch (Exception ex)
            {

                return false;

            }

        } // Fim da função "GuardaListaFicheiroBin()".


        //***********************************************************
        //* Função "GuardaListaFicheiroBinII()"
        //***********************************************************
        public static bool GuardaListaFicheiroBinII(
            string nomeDoFicheiro, List<Empregado02> empregados02)
        {

            try
            {
                // 01. Serialização da lista de objetos
                //     da classe "Empregado02" através
                //     de uma função serializadora que
                //     devolve vetor de "bytes".
                var dadosSerializadosJSON =
                    System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(
                        empregados02, _options);

                // dadosSerializadosJSON -> tipo byte[]


                // 02. Gravação dos dados serializados
                //     num ficheiro.
                //     Solução 02: gravação direta para
                //     o ficheiro.
                File.WriteAllBytes(NomeDoFicheiro, dadosSerializadosJSON);


                return true;
            }
            catch (Exception ex)
            {

                return false;

            }

        } // Fim da função "GuardaListaFicheiroBinII()".


        //***********************************************************
        //* Função "LeFicheiroString()"
        //***********************************************************
        public static List<Empregado02> LeFicheiroString(
            string nomeDoFicheiro)
        {
            try
            {

                // 01. Declaração de uma lista vazia de
                //     objetos da classe "Empregado02".
                List<Empregado02> empregadosLidos =
                    new List<Empregado02>();


                // 02. Obtenção dos dados serializados JSON
                //     a partir do ficheiro.
                string dadosSerializados =
                    File.ReadAllText(nomeDoFicheiro);


                // 03. Des-serialização dos dados lidos e
                //     conversão para lista de objetos da classe
                //     "Empregado02".
                empregadosLidos =
                    System.Text.Json.JsonSerializer
                    .Deserialize<List<Empregado02>>(dadosSerializados);

                return empregadosLidos;

            }
            catch (Exception ex)
            {

                return null;

            }

        } // Fim da função "LeFicheiroString()".


        //***********************************************************
        //* Função "LeFicheiroBytes()"
        //***********************************************************
        public static List<Empregado02> LeFicheiroBytes(
            string nomeDoFicheiro)
        {
            try
            {

                // 01. Declaração de uma lista vazia de
                //     objetos da classe "Empregado02".
                List<Empregado02> empregadosLidos =
                    new List<Empregado02>();


                // 02. Obtenção dos dados serializados JSON
                //     a partir do ficheiro.
                byte[] dadosSerializados =
                    File.ReadAllBytes(nomeDoFicheiro);


                // 03. Des-serialização dos dados lidos e
                //     conversão para lista de objetos da classe
                //     "Empregado02".
                empregadosLidos =
                    System.Text.Json.JsonSerializer
                    .Deserialize<List<Empregado02>>(dadosSerializados);

                return empregadosLidos;

            }
            catch (Exception ex)
            {

                return null;

            }

        } // Fim da função "LeFicheiroBytes()".

    } // Fim da classe C180302_Serializacao_DesSerializacao_JSON_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams