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
    //* Classe "Empregado04"
    //***********************************************************
    public class Empregado04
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
        public Empregado04()
        {
            Id = 0; Nome = ""; Departamento = "";
        }

        public Empregado04(int id, string nome, string departamento)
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


    } // Fim da classe "Empregado04".

    //***********************************************************
    //* Classe "C180304_Serializacao_DesSerializacao_JSON_Newtonsoft_EncDes_AES_Bruna"
    //***********************************************************
    internal class C180304_Serializacao_DesSerializacao_JSON_Newtonsoft_EncDes_AES_Bruna
    {

        // 01. Dados
        // 01.01 Lista vazia para guardar objetos da classe "Empregado04".
        private static List<Empregado04> empregados04 =
            new List<Empregado04>();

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
        public static void MainC180304(string[] args)
        {

            // Definição ou carregamento da chave AES
            C180205_EncDes_AES_V2_Bruna.DefineOuCarregaChaveAES();

            ////////////////////////////////////////////////////
            // 01. Guardar uma lista de objetos da classe "Empregado04"
            //     num ficheiro depois da sua serialização.
            ////////////////////////////////////////////////////
            Console.WriteLine("01. Gravação de uma lista de objetos num ficheiro!");
            try
            {
                // 01. Acrescentar objetos à lista
                empregados04.Add(
                    new Empregado04(1, "Luís Costa", "Direção")
                    );

                empregados04.Add(
                    new Empregado04(2, "Sofia Araújo", "Direção")
                    );

                // 02. Definição do nome do ficheiro
                NomeDoFicheiro = "C:\\Users\\bruno\\serializacaoJSON05AES.json";

                // 03. Guardar dados no ficheiro
                if (GuardaListaNoFicheiroII(NomeDoFicheiro, empregados04))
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
            // 02. Leitura de uma lista de objetos da classe "Empregado04"
            //     de um ficheiro depois da sua des-serialização.
            ////////////////////////////////////////////////////
            Console.WriteLine("02. Leitura de uma lista de objetos de um ficheiro!");
            try
            {
                List<Empregado04> empregadosLidos =
                    new List<Empregado04>();

                empregadosLidos = LeListaFicheiro(NomeDoFicheiro);

                if (empregadosLidos != null)
                {
                    Console.WriteLine("Lista de objetos lidos:");

                    foreach (Empregado04 empregado in empregadosLidos)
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
            List<Empregado04> empregados)
        {

            var resultado = Newtonsoft.Json.JsonConvert.SerializeObject(
                empregados, _settings);

            return resultado;

        } // Fim da função serializadora "JsonSerializerObject()".


        //***********************************************************
        //* Função "GuardaListaNoFicheiro()"
        //***********************************************************
        public static bool GuardaListaNoFicheiro(
            string nomeDoFicheiro, List<Empregado04> empregados)
        {
            try
            {
                // 01. Obtenção dos dados serializados em JSON
                //     da lista de objetos da classe "Empregado04"
                //     a partir de uma função serializadora.
                var dadosSerializadosJSON =
                    JsonSerializerObject(empregados);


                // 02. Encriptação dos dados serializados.
                string dadosEncriptadosAES =
                    C180205_EncDes_AES_V2_Bruna.EncriptaAES(
                        dadosSerializadosJSON);


                // 03. Guardar os dados encriptados no ficheiro.
                //     Solução 01: criação de um objeto escritor
                //     de texto com ligação a um ficheiro.
                using (
                    TextWriter objEscritorTexto =
                    new StreamWriter(nomeDoFicheiro)
                    )
                {
                    // 04. Escrita dos dados encriptados
                    //     no ficheiro
                    objEscritorTexto.Write(dadosEncriptadosAES);

                    // 05. Fechar a ligação ao ficheiro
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
            string nomeDoFicheiro, List<Empregado04> empregados)
        {
            try
            {
                // 01. Obtenção dos dados serializados em JSON
                //     da lista de objetos da classe "Empregado04"
                //     a partir de uma função serializadora.
                var dadosSerializadosJSON =
                    JsonSerializerObject(empregados);


                // 02. Encriptação dos dados serializados.
                string dadosEncriptadosAES =
                    C180205_EncDes_AES_V2_Bruna.EncriptaAES(
                        dadosSerializadosJSON);


                // 03. Guardar os dados encriptados no ficheiro.
                //     Solução 02: gravação direta dos dados no
                //     ficheiro, sem criar objeto escritor.
                File.WriteAllText(nomeDoFicheiro, dadosEncriptadosAES);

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
        public static List<Empregado04> LeListaFicheiro(
            string nomeDoFicheiro)
        {
            try
            {
                // 01. Obtenção dos dados encriptados AES
                //     a partir do ficheiro.
                string dadosEncriptadosAES =
                    File.ReadAllText(nomeDoFicheiro);


                // 02. Desencriptação dos dados lidos para obter
                //     os dados serializados.
                string dadosSerializadosJSON =
                    C180205_EncDes_AES_V2_Bruna.DesencriptaAES(
                        dadosEncriptadosAES);


                // 03. Des-serialização dos dados lidos para
                //     a lista de objetos da classe "Empregado04".
                List<Empregado04> empregadosLidos =
                    Newtonsoft.Json.JsonConvert.DeserializeObject
                    <List<Empregado04>>(dadosSerializadosJSON);

                // 04. Devolve a lista de objetos.
                return empregadosLidos;
            }
            catch (Exception ex)
            {

                return null;

            }

        } // Fim da função "LeListaFicheiro()".

    } // Fim da classe C180304_Serializacao_DesSerializacao_JSON_Newtonsoft_EncDes_AES_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams