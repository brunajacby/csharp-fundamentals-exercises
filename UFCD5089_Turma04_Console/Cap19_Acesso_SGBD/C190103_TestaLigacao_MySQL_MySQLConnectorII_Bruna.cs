//*************************************************************************
//* Capítulo 19 - Acesso a SGBD (Sistema de Gestão de Base de Dados)
//*************************************************************************
//*
//* Exemplo de código para testar a ligação a uma base de dados MySQL
//*  utilizando a classe "MySQLClient" do pacote "MySqlConnector".
//*
//* O pacote "MySqlConnector" é um driver que permite a comunicação entre
//*  aplicações .NET e bases de dados MySQL, tem maior performance e é mais
//*  leve que o pacote "MySql.Data", além de permitir ligações a mais sistemas.
//*
//* Passos:
//*     01. Adicionar a referência ao pacote NuGet "MySqlConnector"
//*         a partir "References" do projeto.
//*         TDR -> Add Reference
//*                -> Search "MySQL" -> Select "MySqlConnector" -> Marcar.
//*         Ou
//*         Instalar o pacote NuGet "MySqlConnector" no projeto.
//*
//*     02. Confirmar a existência do pacote nas "References" do projeto.
//*
//*     03. Acrescentar o "using MySqlConnector;" no início do código.



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace UFCD5089_Turma04_Console.Cap19_Acesso_SGBD
{
    internal class C190103_TestaLigacao_MySQL_MySQLConnectorII_Bruna
    {


        //**************************************************************
        //* Função principal do programa.
        //**************************************************************
        public static void MainC190103(string[] args)
        {


            // 01. Definir a string de ligação à base de dados MySQL.
            string connectionString = "server=localhost;"   // IP ou nome completamente qualificado da máquina onde está instalado o MySQL.
                + "port=3306;"                              // Porto de rede (por pré-definição é o 3306).
                + "user=root;"                              // Utilizador.
                + "password=root;";                         // Password do utilizador.
            // +"database=nome_da_base_de_dados";           // Base de dados (neste caso não é necessária).



            // 02. Criar um objeto de conexão com a base de dados MySQL.
            using (MySqlConnection connection =
                new MySqlConnection(connectionString))
            {
                try
                {
                    // Abrir a conexão.
                    connection.Open();

                    if (connection.State == System.Data.ConnectionState.Open)
                    {

                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.WriteLine("Ligação à base de dados MySQL estabelecida "
                            + "com sucesso!");

                    }
                    else
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.WriteLine("Não foi possivel estabelecer ligação "
                            + "à base de dados MySQL!");

                    }

                }
                catch (Exception ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.WriteLine("Erro ao ligar à base de dados MySQL: "
                        + ex.Message);
                }
                finally
                {
                    // Fechar a conexão.
                    connection.Close();
                    Console.WriteLine("Ligação à base de dados MySQL encerrada.");
                }
            } // Fim do bloco "using" para a conexão MySQL.



        } // Fim da função "Main()".

    } // Fim da classe "C190103_TestaLigacao_MySQL_MySQLConnector_Port_Bruna".
} // Fim do "namespace" UFCD5089_Turma04_Console.Cap19_Acesso_SGBD.