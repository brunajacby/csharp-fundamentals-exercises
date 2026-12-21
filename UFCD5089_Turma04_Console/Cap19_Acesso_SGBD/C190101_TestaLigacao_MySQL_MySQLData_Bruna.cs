//*************************************************************************
//* Capítulo 19 - Acesso a SGBD (Sistema de Gestão de Base de Dados)
//*************************************************************************
//*
//* Exemplo de código para testar a ligação a uma base de dados MySQL
//*  utilizando a classe "MySQLClient" do pacote "MySql.Data".
//*
//* Passos:
//*     01. Adicionar a referência ao pacote NuGet "MySql.Data"
//*         a partir "References" do projeto.
//*         TDR -> Add Reference
//*                -> Search "MySQL" -> Select "MySql.Data" -> Marcar.
//*         Ou
//*         Instalar o pacote NuGet "MySql.Data" no projeto.
//*
//*     02. Confirmar a existência do pacote nas "References" do projeto.
//*
//*     03. Acrescentar o "using MySql.Data.MySqlClient;" no início do código.



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace UFCD5089_Turma04_Console.Cap19_Acesso_SGBD
{
    internal class C190101_TestaLigacao_MySQL_MySQLData_Bruna
    {


        //**************************************************************
        //* Função principal do programa.
        //**************************************************************
        public static void MainC190101(string[] args)
        {


            // 01. Definir a string de ligação à base de dados MySQL.
            string connectionString = "server=localhost;"
                + "user=root;"
                + "password=root;";
            // +"database=nome_da_base_de_dados";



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

    } // Fim da classe "C190101_TestaLigacao_MySQL_MySQLData_Bruna".
} // Fim do "namespace" UFCD5089_Turma04_Console.Cap19_Acesso_SGBD.