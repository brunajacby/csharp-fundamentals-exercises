//*************************************************************************
//* Capítulo 19 - Ligação a SGBD (Sistema de Gestão de Base de Dados) MySQL
//*************************************************************************
//*
//* Teste de ligação com considerações de segurança.
//*
//* Passos para a melhoria da segurança:
//*     01. Autenticação:
//*         Remover os dados de autenticação ou as credenciais do utilizador
//*         do código e colocá-las em variáveis de ambiente do sistema operativo.
//*
//*     02. Encriptação:
//*         Garantir que a comunicação entre o programa cliente
//*         e o programa servidor é encriptada.
//*         -> Ativação do modo de comunicação SSL.
//*
//* Passos para a melhoria da performance, interatividade
//* e experiência do utilizador:
//*     01. Toda a ligação a um recurso remoto deve ser realizada
//*         de modo assíncrono.
//*         -> Execução num thread separado.
//*         -> O programa não fica bloqueado à espera da ligação
//*            ou da execução de uma operação.
//*
//*************************************************************************



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace UFCD5089_Turma04_Console.Cap19_Acesso_SGBD
{
    internal class C190105_TesteLigacao_MySQL_MySQLConnectorIV_Segura_Bruna
    {


        //**************************************************************
        //* Função principal do programa.
        //**************************************************************
        public static async Task MainC190105(string[] args)
        {


            // 01. Obter as credenciais de autenticação para a ligação
            //     através de variáveis de ambiente.
            string? username = Environment.GetEnvironmentVariable("MySQL_USER");
            string? password = Environment.GetEnvironmentVariable("MySQL_PASSWORD");



            // 02. Validar as credenciais obtidas.
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erro: Não foram encontradas as credenciais "
                    + "de autenticação.");
                Console.ResetColor();
                return;     // Termina o programa.
            }



            // 03. Definir a cadeia de Ligação ao SGBD MySQL.

            var construtorCadeiaDeLigacao =
                new MySqlConnectionStringBuilder
                {
                    Server = "localhost",
                    Port = 3306,
                    UserID = username,
                    Password = password,

                    // Database = "nome da base de dados",
                    SslMode = MySqlSslMode.Required,

                    // Tempo máximo para estabelecer a ligação (segundos).
                    ConnectionTimeout = 5,

                    // Tempo máximo para conexão não ativa.
                    ConnectionIdleTimeout = 3
                };



            // 04. Criar o objeto de conexão ao SGBD MySQL.
            //     Estabelecimento da conexão.

            await using var conexao =
            new MySqlConnection(construtorCadeiaDeLigacao.ConnectionString);

            try
            {

                // 05. Abrir a ligação de forma assincrona
                //
                await conexao.OpenAsync();


                if (conexao.State == System.Data.ConnectionState.Open)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Ligação ao SGBD MySQL estabelecida com "
                        + "sucesso.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Não foi possível estabelecer ligação "
                        + "ao SGBD MySQL.");
                    Console.ResetColor();
                }


            }
            catch (MySqlException e)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erro MySQL ao estabelecer ligação!");
                Console.WriteLine($"Código: {e.Number}.");
                Console.WriteLine($"Mensagem: {e.Message}.");
                Console.ResetColor();


            }
            catch (OperationCanceledException e)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("A tentativa de ligação ao SGBD MySQL "
                    + "foi cancelada!");
                Console.ResetColor();


            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erro inesperado ao ligar ao SGBD MySQL: "
                    + e.Message);
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("Teste de ligação ao SGBD MySQL terminado.");
            }



        } // Fim da função "Main()".

    } // Fim da classe "C190105_TesteLigacao_MySQL_MySQLConnectorIV_Segura_Bruna".
}