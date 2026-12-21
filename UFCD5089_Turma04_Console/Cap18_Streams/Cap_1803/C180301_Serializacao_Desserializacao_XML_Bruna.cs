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
//*
//***************************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    //***********************************************************
    //* Classe "Empregado01"
    //***********************************************************
    public class Empregado01
    {

        // 01. Dados da classe
        [XmlElement("Id")]
        public int Id { get; set; }

        [XmlElement("Name")]
        public string Nome { get; set; }

        [XmlElement("Departamento")]
        public string Departamento { get; set; }


        // 02. Funções ou métodos

        // 02.01 Construtores
        public Empregado01()
        {
            Id = 0; Nome = ""; Departamento = "";
        }

        public Empregado01(int id, string nome, string departamento)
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


    } // Fim da classe "Empregado01".

    //***********************************************************
    //* Classe "C180301_Serializacao_DesSerializacao_XML_Bruna"
    //***********************************************************
    public class C180301_Serializacao_DesSerializacao_XML_Bruna
    {
        // 01. Dados
        private static List<Empregado01> empregados = new List<Empregado01>();

        // 02. Funções ou métodos

        // 02.01 Função Principal do Programa
        public static void MainC180301(string[] args)
        {

            // 01. Guardar um objeto serializado
            //     num ficheiro.
            try
            {
                // 01.01 Criação de um objeto da classe "Empregado01"
                Empregado01 empregado01 =
                    new Empregado01(1, "Maria Pereira", "Contabilidade");

                // 01.02 Criação de um objeto serializador XML,
                //       para serializar objetos da classe "Empregado01".
                XmlSerializer serializador =
                    new XmlSerializer(typeof(Empregado01));

                // 01.03 Criação de um objeto escritor com ligação
                //       a um ficheiro.
                string nomeFicheiro = "C:\\Users\\bruno\\Serializacao01.xml";
                TextWriter escritor =
                    new StreamWriter(nomeFicheiro);

                // 01.04 Serialização do Objeto e gravação dos dados
                //       serializados no ficheiro.
                serializador.Serialize(escritor, empregado01);

                // 01.05 Fecho da ligação com o ficheiro.
                escritor.Close();

                Console.WriteLine("Objeto serializado e gravado "
                    + $"com sucesso no ficheiro {nomeFicheiro}!");

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Escrita de objeto concluída!");

            }
            Console.WriteLine();

            ////////////////////////////////////////////////////
            // 02. Guardar uma lista de objetos serializados
            //     num ficheiro.
            ////////////////////////////////////////////////////
            try
            {

                empregados.Add(
                    new Empregado01(2, "Ana Batista", "Vendas")
                    );

                empregados.Add(
                    new Empregado01(3, "Baltazar Batista", "Logistica")
                    );

                string nomeFicheiro2 = "C:\\Users\\bruno\\Serializacao02.xml";

                if (GuardaListaFicheiro(nomeFicheiro2, empregados))
                {

                    Console.WriteLine("Lista de objetos serializados "
                        + "e gravados "
                        + $"com sucesso no ficheiro {nomeFicheiro2}!");

                }
                else
                {
                    Console.WriteLine($"Erro de gravação no ficheiro {nomeFicheiro2}!");
                }

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Escrita de Lista de objetos concluída!");

            }
            Console.WriteLine();


            ////////////////////////////////////////////////////
            // 03. Ler uma lista de objetos serializados
            //     a partir de um ficheiro.
            //     Ler os dados serializados de um ficheiro,
            //     des-serializa-los e carregar esses dados
            //     para uma lista de objetos da classe
            //     "Empregado01".
            ////////////////////////////////////////////////////
            try
            {
                List<Empregado01> empregadosLidos =
                    new List<Empregado01>();

                string nomeFicheiro2 = "C:\\Users\\bruno\\Serializacao02.xml";

                empregadosLidos = LeListaDeFicheiro(nomeFicheiro2);

                if (empregadosLidos != null)
                {
                    Console.WriteLine("Lista de empregados:");

                    foreach (Empregado01 empregado in empregadosLidos)
                    {
                        Console.WriteLine(empregado.ToString());
                    }

                    Console.WriteLine("Lista de empregados obtida com sucesso!");
                }
                else
                {
                    Console.WriteLine("Não foram encontrados empregados "
                        + $"no ficheiro {nomeFicheiro2}!");

                }

            }
            catch (Exception ex)
            {

                Console.WriteLine("Erro: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Leitura de lista de objetos concluída!");

            }

        } // Fim da função "Main()".


        //***********************************************************
        //* Função "GuardaListaFicheiro()"
        //***********************************************************
        public static bool GuardaListaFicheiro(
            string nomeFicheiro, List<Empregado01> empregados)
        {

            try
            {
                // 01. Criação de um objeto serializador XML
                //     para listas de objetos da classe "Empregado01".
                XmlSerializer serializador =
                    new XmlSerializer(typeof(List<Empregado01>));


                // 02. Criação de um objeto escritor de texto, ligado
                //     ao ficheiro.
                using (TextWriter escritor =
                    new StreamWriter(nomeFicheiro))
                {

                    // 03. Serialização da lista e gravação dos
                    //     dados serializados no ficheiro.
                    serializador.Serialize(escritor, empregados);

                    // 04. Fecho da ligação ao ficheiro.
                    escritor.Close();

                }

                return true;

            }
            catch (Exception e)
            {
                return false;
            }

        }


        //***********************************************************
        //* Função "LeListaDeFicheiro()"
        //***********************************************************
        public static List<Empregado01> LeListaDeFicheiro(string nomeFicheiro)
        {

            try
            {
                // 01. Declaração de uma lista vazia de objetos
                //     da classe "Empregado01".
                List<Empregado01> empregadosLidos = new List<Empregado01>();

                // 02. Criação de um objeto serializador para des-serializar
                //     os dados do ficheiro, uma vez que eles estão serializados.
                XmlSerializer serializador =
                    new XmlSerializer(typeof(List<Empregado01>));

                // 03. Criação do objeto leitor de dados no formato XML
                //     com ligação a um ficheiro.
                using (TextReader objLeitor =
                    new StreamReader(nomeFicheiro))
                {
                    empregadosLidos =
                        (List<Empregado01>)serializador.Deserialize(objLeitor);

                    objLeitor.Close();
                }

                return empregadosLidos;

            }
            catch (Exception ex)
            {

                return null;
            }


        } // Fim da função "LeListaDeFicheiro()".

    } // Fim da classe C180301_Serializacao_DesSerializacao_XML_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams