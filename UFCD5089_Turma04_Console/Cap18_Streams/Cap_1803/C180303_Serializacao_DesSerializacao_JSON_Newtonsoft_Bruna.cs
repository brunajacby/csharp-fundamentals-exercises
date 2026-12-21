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
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    //***********************************************************
    //* Classe "Empregado03"
    //***********************************************************
    public class Empregado03
    {

        // 01. Dados da classe
        [JsonProperty("Id")]
        public int Id { get; set; }

        [JsonProperty("Name")]
        public string Nome { get; set; }

        [JsonProperty("Departamento")]
        public string Departamento { get; set; }


        // 02. Funções ou métodos

        // 02.01 Construtores
        public Empregado03()
        {
            Id = 0; Nome = ""; Departamento = "";
        }

        public Empregado03(int id, string nome, string departamento)
        {
            Id = id; Nome = nome; Departamento = departamento;
        }

        // 02.02 Função "ToString()"
        public override string ToString()
        {

            return "Id = " + Id
                + ", Nome = " + Nome
                + ", Departamento = " + Departamento + ".";

        }


    } // Fim da classe "Empregado03".

    //***********************************************************
    //* Classe "C180303_Serializacao_DesSerializacao_JSON_Newtonsoft_Bruna"
    //***********************************************************
    internal class C180303_Serializacao_DesSerializacao_JSON_Newtonsoft_Bruna
    {

        // 01. Dados
        // 01.01 Lista vazia para guardar objetos da classe "Empregado03".
        private static List<Empregado03> empregados03 =
            new List<Empregado03>();

        // 01.02 Declaração ou criação do objeto de configuração
        //       do serializador.
        private static readonly JsonSerializerSettings _settings =
            new JsonSerializerSettings()
            {
                Formatting = Newtonsoft.Json.Formatting.Indented,
                ContractResolver = new DefaultContractResolver()
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                },
            };

        // 01.03 Propriedade do nome do ficheiro
        public static string NomeDoFicheiro { get; set; }


        // 02. Funções ou métodos

        //***********************************************************
        //* Função Principal do Programa
        //***********************************************************
        public static void MainC180303(string[] args)
        {

            ////////////////////////////////////////////////////
            // 01. Guardar uma lista de objetos da classe "Empregado03"
            //     num ficheiro depois da sua serialização.
            ////////////////////////////////////////////////////
            Console.WriteLine("01. Gravação de uma lista de objetos num ficheiro!");
            try
            {
                // 01. Acrescentar objetos à lista
                empregados03.Add(
                    new Empregado03(1, "Luís Costa", "Direção")
                    );

                empregados03.Add(
                    new Empregado03(2, "Sofia Araújo", "Direção")
                    );

                // 02. Definição do nome do ficheiro
                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON04.json";

                // 03. Guardar dados no ficheiro
                if (GuardaListaNoFicheiroII(NomeDoFicheiro, empregados03))
                {
                    Console.WriteLine("Gravação da lista de objetos no "
                        + $"ficheiro '{NomeDoFicheiro}' efetuada com sucesso!");
                }
                else
                {
                    Console.WriteLine("Não foi possível gravar a lista "
                        + $"de objetos no ficheiro '{NomeDoFicheiro}'.");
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
            // 02. Leitura de uma lista de objetos da classe "Empregado03"
            //     de um ficheiro depois da sua des-serialização.
            ////////////////////////////////////////////////////
            Console.WriteLine("02. Leitura de uma lista de objetos de um ficheiro!");
            try
            {
                List<Empregado03> empregadosLidos =
                    new List<Empregado03>();

                empregadosLidos = LeListaFicheiro(NomeDoFicheiro);

                if (empregadosLidos != null)
                {
                    Console.WriteLine("Lista de objetos lidos:");

                    foreach (Empregado03 empregado in empregadosLidos)
                    {
                        Console.WriteLine(empregado.ToString());
                    }
                }
                else
                {
                    Console.WriteLine("Não foi possível ler a lista de "
                        + $"objetos do ficheiro '{NomeDoFicheiro}'.");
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
        //* Função serializadora "JsonSerializerObject()"
        //***********************************************************
        //* Tipo de serialização: JSON
        //* Tipo de serializador: Newtonsoft.Json
        //***********************************************************
        //* Devolve uma 'string' com os dados serializados.
        //***********************************************************
        public static string JsonSerializerObject(
            List<Empregado03> empregados)
        {

            var resultado = Newtonsoft.Json.JsonConvert.SerializeObject(
                empregados, _settings);

            return resultado;

        } // Fim da função serializadora "JsonSerializerObject()".


        //***********************************************************
        //* Função "GuardaListaNoFicheiro()"
        //***********************************************************
        public static bool GuardaListaNoFicheiro(
            string nomeDoFicheiro, List<Empregado03> empregados)
        {
            try
            {
                // 01. Obtenção dos dados serializados em JSON
                //     da lista de objetos da classe "Empregado03"
                //     a partir de uma função serializadora.
                var dadosSerializadosJSON =
                    JsonSerializerObject(empregados);


                // 02. Guardar os dados serializados no ficheiro.
                //     Solução 01: criação de um objeto escritor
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

        } // Fim da função "GuardaListaNoFicheiro()".


        //***********************************************************
        //* Função "GuardaListaNoFicheiroII()"
        //***********************************************************
        public static bool GuardaListaNoFicheiroII(
            string nomeDoFicheiro, List<Empregado03> empregados)
        {
            try
            {
                // 01. Obtenção dos dados serializados em JSON
                //     da lista de objetos da classe "Empregado03"
                //     a partir de uma função serializadora.
                var dadosSerializadosJSON =
                    JsonSerializerObject(empregados);


                // 02. Guardar os dados serializados no ficheiro.
                //     Solução 02: gravação direta dos dados no
                //     ficheiro, sem criar objeto escritor.
                File.WriteAllText(nomeDoFicheiro, dadosSerializadosJSON);

                return true;
            }
            catch (Exception ex)
            {

                return false;

            }

        } // Fim da função "GuardaListaNoFicheiroII()".


        //***********************************************************
        //* Função "LeListaFicheiro()"
        //***********************************************************
        public static List<Empregado03> LeListaFicheiro(
            string nomeDoFicheiro)
        {
            try
            {
                // 01. Obtenção dos dados serializados JSON
                //     a partir do ficheiro.
                string dadosSerializadosJSON =
                    File.ReadAllText(nomeDoFicheiro);


                // 02. Des-serialização dos dados lidos para
                //     a lista de objetos da classe "Empregado03".
                List<Empregado03> empregadosLidos =
                    Newtonsoft.Json.JsonConvert.DeserializeObject
                    <List<Empregado03>>(dadosSerializadosJSON);

                return empregadosLidos;
            }
            catch (Exception ex)
            {

                return null;

            }

        } // Fim da função "LeListaFicheiro()".

    } // Fim da classe C180303_Serializacao_DesSerializacao_JSON_Newtonsoft_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams