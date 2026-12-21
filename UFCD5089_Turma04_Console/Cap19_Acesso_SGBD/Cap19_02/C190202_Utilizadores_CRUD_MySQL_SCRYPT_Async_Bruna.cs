//*************************************************************************
//* Capítulo 19 - Ligação a SGBD (Sistema de Gestão de Base de Dados) MySQL
//*************************************************************************
//*
//* Enunciado:
//*     Criação de um programa em C#.NET que permite efetuar as
//*     operações CRUD numa tabela de utilizadores.
//*
//* Passos:
//*     01. Instalar o programa de sistema de gestão de base de dados
//*         MySQL Server.
//*
//*     02. Depois da sua instalação, aceder a um programa cliente MySQL,
//*         como por exemplo o MySQL Workbench ou o MySQL Command Line Client,
//*         e criar uma base de dados.
//*
//*     03. Criar a tabela de utilizadores na base de dados.
//*
//*     04. Criar um projeto de aplicação de consola.
//*
//*     05. Adicionar a referência ao pacote NuGet "MySqlConnector"
//*         ou simplesmente instalar o pacote NuGet "MySqlConnector" no projeto.
//*         -> Install-Package MySqlConnector
//*
//*     06. Acrescentar o "using MySqlConnector;" no início do código.
//*
//*************************************************************************
//* Hashing de palavras-passe com SCRYPT:
//*
//*  - Hashing é o processo de transformar uma entrada
//*    (como uma palavra-passe) em uma saída fixa e irreversível.
//*
//*  - Tal como a encriptação, o hashing é utilizado para proteger dados sensíveis,
//*    como palavras-passe.
//*
//*  - Hashing vs Encriptação:
//*    - Encriptação é reversível (pode ser decriptada), enquanto o hashing é irreversível.
//*    - Encriptação é essencialmente utilizada para garantir a confidencialidade dos dados,
//*      enquanto o hashing é utilizado para garantir a integridade e autenticidade dos dados.
//*      Confidencialidade: impedir que os dados sejam lidos por pessoas não autorizadas.
//*      Integridade: garantir que os dados não foram alterados ou corrompidos durante
//*           a transmissão ou armazenamento.
//*
//*  - Algoritmos de hashing populares incluem:
//*    MD5, SHA-1, SHA-256, bcrypt, scrypt, argon2d.
//*
//*    - MD5 (Message-Digest Algorithm 5) - Produz um hash de 128 bits (16 bytes)
//*        já está obsoleto e não é recomendado para uso em segurança.
//*    - SHA-1 (Secure Hash Algorithm 1) - Produz um hash de 160 bits (20 bytes)
//*      e já está obsoleto e não é recomendado para uso em segurança.
//*
//*  - SCRYPT é um algoritmo de hashing projetado para ser resistente.
//*    Instalação de pacotes NuGet para hashing com SCRYPT:
//*    - Install-Package Scrypt.Net
//*
//*************************************************************************
//* Nesta versão, prepara-se o código que implementa as operações CRUD numa tabela de
//* utilizadores, para funcionar com acesso a um Servidor de Base de Dados remoto.
//*
//*   -> Lançar toda a operação de acesso ao SGBD MySQL numa "thread" separada,
//*      através do modificador "await".
//*   -> Toda a função que tem operações "await" deve funcionar em ambiente
//*      assíncrono, através do modificador "async".
//*
//*   Desta forma estas operações não interrompem o fluxo de execução da aplicação
//*   principal.
//*************************************************************************
/*
          -- Apaga a base de dados "utilizadoresDB" se existir.
          DROP DATABASE IF EXISTS utilizadoresDB;

          -- Cria uma nova base de dados com o nome "utilizadoresDB".
          CREATE DATABASE IF NOT EXISTS utilizadoresDB;

          -- Confirmar a criação da base de dados.
          SHOW DATABASES;

          -- Seleciona a base de dados para ser utilizada.
          USE utilizadoresDB;

          -- Confirmar a base de dados selecionada.
          SELECT DATABASE();


          -- Criar a tabela "Utilizador" se não existir.
          CREATE TABLE IF NOT EXISTS `Utilizador` (
              `userId` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
              `priNome` VARCHAR(100) NOT NULL,
              `Apelido` VARCHAR(100) NOT NULL,
              `username` VARCHAR(100) NOT NULL,
              `email` VARCHAR(100) NOT NULL UNIQUE,
              `palavra_passe` VARCHAR(255) NOT NULL
          ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

          -- Confirmar a criação da tabela.
          SHOW TABLES;

          -- Visualizar a estrutura da tabela.
          DESCRIBE Utilizador;

          -- Visualizar a estrutura da tabela com mais pormenor.
          SHOW FULL COLUMNS FROM Utilizador;

          -- Listar os utilizadores (registos) da tabela.
          SELECT * FROM Utilizador;

*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using Scrypt;

namespace UFCD5089_Turma04_Console.Cap19_Acesso_SGBD
{
    internal class C190202_Utilizadores_CRUD_MySQL_SCRYPT_Async_Bruna
    {


        // 01. Dados
        // 01.01 Definir a string de ligação à base de dados MySQL.
        //    "Server"   - IP ou FQDN do servidor.
        //    "Port"     - porta do servidor - por predefinição 3306.
        //    "User ID"  - nome do utilizador.
        //    "Password" - palavra-passe desse utilizador.
        //    "Database" - opcional: nome da base de dados.


        private static string cadeiaDeConexao = "server=localhost;"
            + "port=3306;"
            + "user=root;"
            + "password=root;"
            + "database=utilizadoresDB;";


        // 02. Funções ou Métodos

        //**************************************************************
        //* Função principal do programa.
        //**************************************************************
        public static async Task MainC190202(string[] args)
        {
            // Dados.
            char escolha = ' ';
            bool queroSair = false;


            // Algoritmo.

            // Ciclo principal.
            do
            {
                MostrarMenu();
                escolha = ObterEscolha(escolha);
                queroSair = await ProcessarEscolha(escolha, queroSair);

            } while (!queroSair);

            Despedida();

        } // Fim da função "Main()".



        //**************************************************************
        //* Definição das outras funções ou métodos.
        //**************************************************************


        //**************************************************************
        //* Função "MostrarMenu()".
        //**************************************************************
        public static void MostrarMenu()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("**************************************");
            Console.WriteLine("*  Menu de Operações CRUD - MySQL    *");
            Console.WriteLine("**************************************");
            Console.WriteLine("* 1. Criar um novo utilizador.       *");
            Console.WriteLine("* 2. Listar todos os utilizadores.   *");
            Console.WriteLine("* 3. Atualizar um utilizador.        *");
            Console.WriteLine("* 4. Autenticar utilizador.          *");
            Console.WriteLine("* 5. Apagar um utilizador.           *");
            Console.WriteLine("* 6. Sair do programa.               *");
            Console.WriteLine("**************************************");
            Console.WriteLine();

        } // Fim da função "MostrarMenu()".


        //**************************************************************
        //* Função "ObterEscolha()".
        //**************************************************************
        public static char ObterEscolha(char escolha)
        {
            Console.Write("Escolha uma opção (1-6) [2]: ");
            string? resposta = Console.ReadLine();

            if (string.IsNullOrEmpty(resposta))
            {
                escolha = '2'; // Valor predefinido se o utilizador
                               // não inserir nada.
            }
            else
            {
                escolha = resposta[0];
            }

            return escolha;
        } // Fim da função "ObterEscolha()".


        //**************************************************************
        //* Função "ProcessarEscolha()".
        //**************************************************************
        public static async Task<bool> ProcessarEscolha(char escolha, bool queroSair)
        {
            switch (escolha)
            {
                case '1':
                    await CriarUtilizador();
                    break;
                case '2':
                    await ListarUtilizadores();
                    break;
                case '3':
                    await AtualizarUtilizador();
                    break;
                case '4':
                    await AutenticarUtilizador();
                    break;
                case '5':
                    await ApagarUtilizador();
                    break;
                case '6':
                    Console.Write("Tem a certeza que quer sair (S/N) [N]? ");
                    string? resposta = Console.ReadLine();
                    if (!string.IsNullOrEmpty(resposta) && resposta.ToLower() == "s")
                    {
                        queroSair = true;
                    }
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
            return queroSair;
        } // Fim da função "ProcessarEscolha()".


        //**************************************************************
        //* Função "CriarUtilizador()".
        //**************************************************************
        public static async Task CriarUtilizador()
        {
            Console.WriteLine("Inserção de Utilizador:");
            Console.WriteLine("-----------------------");
            Console.WriteLine();

            // 01. Obtenção dos dados do novo utilizador.
            Console.Write("Qual o nome do novo utilizador? ");
            string? priNome = Console.ReadLine();

            Console.Write("Qual o apelido do novo utilizador? ");
            string? apelido = Console.ReadLine();

            Console.Write("Qual o username do novo utilizador? ");
            string? username = Console.ReadLine();

            Console.Write("Qual é a palavra-passe do novo utilizador? ");
            string? palavraPasse = Console.ReadLine();

            Console.Write("Qual o email do novo utilizador? ");
            string? email = Console.ReadLine();

            if (string.IsNullOrEmpty(priNome) || string.IsNullOrEmpty(apelido)
                || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(palavraPasse)
                || string.IsNullOrEmpty(email))
            {
                Console.WriteLine("Não inseriu pelo menos um dos valores pedidos!");
                Pausa();
                return;
            }

            string palavraPasseHash = HashPasswordComSCRYPT(palavraPasse);



            // 02. Inserção do novo utilizador na base de dados MySQL.
            try
            {

                // Criar um objeto de conexão ao SGBD MySQL -> Base de Dados
                // - implica o estabelecimento da ligação.

                await using
                    MySqlConnection conexao = new MySqlConnection(cadeiaDeConexao);


                await conexao.OpenAsync();

                string comandoSQL = "INSERT INTO Utilizador "
                    + "(priNome, Apelido, username, email, palavra_passe) "
                    + "VALUES (@priNome, @Apelido, @username, @email, @palavra_passe)";

                await using MySqlCommand command =
                        new MySqlCommand(comandoSQL, conexao);

                command.Parameters.AddWithValue("@priNome", priNome);
                command.Parameters.AddWithValue("@Apelido", apelido);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@palavra_passe", palavraPasseHash);

                await command.ExecuteNonQueryAsync();
                await conexao.CloseAsync();


                Console.WriteLine();
                Console.WriteLine("Utilizador criado com sucesso!");


            } // Fim do "try".
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Ocorreu um erro ao criar o utilizador: "
                    + ex.Message);
            }
            finally
            {
                Console.WriteLine("Operação concluída.");
                Pausa();
            }
        } // Fim da função "CriarUtilizador()".


        //**************************************************************
        //* Função "ListarUtilizadores()".
        //**************************************************************
        public static async Task ListarUtilizadores()
        {
            Console.WriteLine();
            Console.WriteLine("Listagem de Utilizadores:");
            Console.WriteLine("-------------------------");
            Console.WriteLine();

            try
            {
                await using MySqlConnection conexao =
                    new MySqlConnection(cadeiaDeConexao);

                await conexao.OpenAsync();

                string comandoSQL = "SELECT * FROM Utilizador";

                await using MySqlCommand command =
                        new MySqlCommand(comandoSQL, conexao);


                await using MySqlDataReader reader =
                    await command.ExecuteReaderAsync();

                bool existemUtilizadores = false;

                while (await reader.ReadAsync())
                {
                    existemUtilizadores = true;

                    int userId = reader.GetInt32("userId");
                    string priNome = reader.GetString("priNome");
                    string apelido = reader.GetString("Apelido");
                    string username = reader.GetString("username");
                    string email = reader.GetString("email");
                    Console.WriteLine($"ID: {userId}, Nome: {priNome}, "
                        + $"Apelido: {apelido}, Username: {username}, Email: {email}");
                }
                if (!existemUtilizadores)
                {
                    Console.WriteLine("Não existem utilizadores na base de dados.");
                }

                reader.Close();

                await conexao.CloseAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Ocorreu um erro ao listar os utilizadores: " + ex.Message);
            }
            finally
            {
                Console.WriteLine();
                Console.WriteLine("Listagem de utilizadores concluída!");
                Pausa();
            }
        } // Fim da função "ListarUtilizadores()".


        //**************************************************************
        //* Função "ListarUtilizadorPorId()"
        //**************************************************************
        public static async Task<bool> ListarUtilizadorPorId(int userId)
        {
            try
            {
                await using
                    MySqlConnection conexao = new MySqlConnection(cadeiaDeConexao);

                await conexao.OpenAsync();

                string comandoSQL = "SELECT * FROM Utilizador WHERE userId = @userId";

                await using MySqlCommand command =
                        new MySqlCommand(comandoSQL, conexao);
                command.Parameters.AddWithValue("@userId", userId);


                await using MySqlDataReader reader =
                    await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    string priNome = reader.GetString("priNome");
                    string apelido = reader.GetString("Apelido");
                    string username = reader.GetString("username");
                    string email = reader.GetString("email");
                    Console.WriteLine($"ID: {userId}, Nome: {priNome}, "
                        + $"Apelido: {apelido}, Username: {username}, Email: {email}");

                    reader.Close(); await conexao.CloseAsync();
                    return true; // Utilizador encontrado
                }
                else
                {
                    Console.WriteLine($"Utilizador com ID {userId} não encontrado.");
                    reader.Close(); await conexao.CloseAsync();

                }

            } // Fim do "try".
            catch (Exception ex)
            {
                Console.WriteLine("Ocorreu um erro ao listar o utilizador: " + ex.Message);
                Pausa();

            }
            finally
            {

            }
            return false; // Retorna false se ocorrer um erro
        } // Fim da função "ListarUtilizadorPorId()".


        //**************************************************************
        //* Função "AtualizarUtilizador()".
        //**************************************************************
        public static async Task AtualizarUtilizador()
        {
            // 01. Título da operação.
            Console.WriteLine();
            Console.WriteLine("Atualização de Utilizador:");
            Console.WriteLine("--------------------------");
            Console.WriteLine();


            // 02. Obter o ID do utilizador a atualizar.
            Console.Write("Qual o ID do utilizador a atualizar? ");
            //int userId = 0;


            // 03. Validar a entrada do ID do utilizador
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine();
                Console.WriteLine("ID inválido. Não forneceu um valor inteiro!");
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return;
            }


            // 04. Entrada Válida Verificar se o utilizador existe
            if (!await ListarUtilizadorPorId(userId))
            {
                Console.WriteLine();
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return; // Sai da função se o utilizador não existir
            }


            // 05. Id do Utilizador é válido e existe na base de dados.
            //     Obter os dados atuais do utilizador selecionado a partir da base de dados
            //     para extrair antes atualização.

            string priNomeAtual = string.Empty;
            string apelidoAtual = string.Empty;
            string usernameAtual = string.Empty;
            string emailAtual = string.Empty;
            string hashPalavraPasseAtual = string.Empty;


            try
            {

                await using
                    MySqlConnection conexao = new MySqlConnection(cadeiaDeConexao);



                await conexao.OpenAsync();

                string comandoSQL = "SELECT * FROM Utilizador WHERE userId = @userId";

                await using
                MySqlCommand command = new MySqlCommand(comandoSQL, conexao);

                command.Parameters.AddWithValue("@userId", userId);

                await using MySqlDataReader reader =
                    await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    priNomeAtual = reader.GetString("priNome");
                    apelidoAtual = reader.GetString("Apelido");
                    usernameAtual = reader.GetString("username");
                    emailAtual = reader.GetString("email");
                    hashPalavraPasseAtual = reader.GetString("palavra_passe");
                }

                reader.Close();
                await conexao.CloseAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Ocorreu um erro ao obter os dados do utilizador: " + ex.Message);
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return; // Sai da função se ocorrer um erro ao obter os dados do utilizador
            }



            // 06. Solicitar ao utilizador os novos dados para atualização,
            //     mostrando os valores atuais como referência.

            Console.WriteLine();
            Console.WriteLine("Prima ENTER para manter o valor atual ou insira um novo valor:");
            Console.WriteLine();


            // Obter os novos dados do utilizador
            Console.Write($"Qual o novo nome do utilizador [{priNomeAtual}]? ");
            string? novoPriNome = Console.ReadLine();

            if (string.IsNullOrEmpty(novoPriNome))
            {
                novoPriNome = priNomeAtual;
            }

            Console.Write($"Qual o novo apelido do utilizador [{apelidoAtual}]? ");
            string? novoApelido = Console.ReadLine();

            if (string.IsNullOrEmpty(novoApelido))
            {
                novoApelido = apelidoAtual;
            }


            Console.Write($"Qual o novo username do utilizador [{usernameAtual}]? ");
            string? novoUsername = Console.ReadLine();


            if (string.IsNullOrEmpty(novoUsername))
            {
                novoUsername = usernameAtual;
            }

            Console.Write("Qual é a nova palavra-passe do utilizador [ENTER para manter a atual]? ");
            string? novaPalavraPasse = Console.ReadLine();

            string novaPalavraPasseHash = string.Empty;

            if (string.IsNullOrEmpty(novaPalavraPasse))
            {
                novaPalavraPasseHash = hashPalavraPasseAtual;
            }
            else
            {
                novaPalavraPasseHash = HashPasswordComSCRYPT(novaPalavraPasse);

            }


            Console.Write($"Qual o novo email do utilizador [{emailAtual}]? ");
            string? novoEmail = Console.ReadLine();

            if (string.IsNullOrEmpty(novoEmail))
            {

                novoEmail = emailAtual;
            }

            // 07. Atualização dos valores do utilizador
            try
            {
                await using
                    MySqlConnection conexao = new MySqlConnection(cadeiaDeConexao);


                // Abertura da ligação.
                await conexao.OpenAsync();

                // Definição do comando SQL a executar.
                string comandoSQL = "UPDATE Utilizador SET "
                    + "priNome = @priNome, "
                    + "Apelido = @apelido, "
                    + "username = @username, "
                    + "email = @email, "
                    + "palavra_passe = @palavra_passe "
                    + "WHERE userId = @userId";

                // Criação do objeto do comando
                await using MySqlCommand command =
                    new MySqlCommand(comandoSQL, conexao);

                // Acrescento dos respetivos parâmetros.
                command.Parameters.AddWithValue("@priNome", novoPriNome);
                command.Parameters.AddWithValue("@apelido", novoApelido);
                command.Parameters.AddWithValue("@username", novoUsername);
                command.Parameters.AddWithValue("@email", novoEmail);
                command.Parameters.AddWithValue("@palavra_passe", novaPalavraPasseHash);
                command.Parameters.AddWithValue("@userId", userId);

                // Execução do comando.

                int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

                if (numLinhasAfetadas > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Utilizador atualizado com sucesso!");
                }

                await conexao.CloseAsync();

            } // Fim do try.
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Ocorreu um erro ao atualizar os dados do utilizador: " + ex.Message);

            }
            finally
            {
                Console.WriteLine("Operação de atualização concluída!");
                Pausa();

            }
        } // Fim da função "AtualizarUtilizador()".


        //**************************************************************
        //* Função "ApagarUtilizador()".
        //**************************************************************
        public static async Task ApagarUtilizador()
        {

            Console.WriteLine();
            Console.WriteLine("Eliminação de Utilizador:");
            Console.WriteLine("-------------------------");
            Console.WriteLine();

            Console.Write("Insira o ID do utilizador a apagar: ");


            if (int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine();
                // Listar o utilizador antes de apagar
                if (!await ListarUtilizadorPorId(userId))
                {

                    Console.WriteLine("Operação de eliminação de utilizador cancelada!");
                    Pausa();
                    return;
                }
                else
                {
                    Console.WriteLine();
                    Console.Write($"Tem a certeza que quer apagar o utilizador "
                        + $"com ID {userId} (S/N) [N]? ");
                    string? resposta = Console.ReadLine();

                    if (string.IsNullOrEmpty(resposta))
                    {
                        resposta = "n"; // Valor predefinido se o utilizador
                                        // não inserir nada.
                    }

                    if (resposta?.ToLower() == "s")
                    {
                        try
                        {
                            await using MySqlConnection conexao =
                                new MySqlConnection(cadeiaDeConexao);

                            await conexao.OpenAsync();
                            string comandoSQL =
                                    "DELETE FROM Utilizador WHERE userId = @userId";
                            await using MySqlCommand command =
                                    new MySqlCommand(comandoSQL, conexao);
                            command.Parameters.AddWithValue("@userId", userId);

                            int rowsAffected =
                            await command.ExecuteNonQueryAsync();
                            if (rowsAffected > 0)
                            {
                                Console.WriteLine();
                                Console.WriteLine("Utilizador apagado com sucesso!");
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ocorreu um erro ao apagar o utilizador: "
                                + ex.Message);
                        }
                        finally
                        {
                            Console.WriteLine();
                            Console.WriteLine("Operação de eliminação de utilizador concluída.");
                            Pausa();
                        }
                    }
                } // Fim do else (utilizador encontrado)
            } // Fim do if (int.TryParse(...))
            else
            {
                Console.WriteLine("ID inválido. Por favor, insira um número inteiro.");
                Pausa();
            }
        } // Fim da função "ApagarUtilizador()".


        //**************************************************************
        //* Função "Pausa()".
        //**************************************************************
        public static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Prima qualquer tecla para continuar... ");
            Console.ReadKey();
        } // Fim da função "Pausa()".


        //**************************************************************
        //* Função "Despedida()".
        //**************************************************************
        public static void Despedida()
        {
            Console.WriteLine();
            Console.WriteLine("Obrigado por utilizar o programa!");
            //Pausa();
        } // Fim da função "Despedida()".


        //**************************************************************
        //* Função "AutenticarUtilizador()".
        //**************************************************************
        public static async Task AutenticarUtilizador()
        {
            // 01. Titulo da operação
            Console.WriteLine();
            Console.WriteLine("Autenticação de Utilizador:");
            Console.WriteLine("---------------------------");
            Console.WriteLine();

            // 02. Obter as credenciais do utilizador
            Console.Write("Username: ");
            string? username = Console.ReadLine();


            Console.Write("Palavra-passe: ");
            string? palavraPasseLogin = Console.ReadLine();
            Console.WriteLine();

            if (string.IsNullOrEmpty(username)
                || string.IsNullOrEmpty(palavraPasseLogin))
            {
                Console.WriteLine("Não inseriu as credenciais completas!");
                Pausa();
                return;
            }

            // 03. Consulta da base de dados para verificação das credenciais.
            //     - Verificar se o "username" fornecido existe na base de dados.
            //     - Se existir, então obter a palavra-passe hasheada armazenada na base de dados.

            try
            {
                await using
                    MySqlConnection conexao = new MySqlConnection(cadeiaDeConexao);



                await conexao.OpenAsync();

                string comandoSQL = "SELECT palavra_passe FROM Utilizador "
                    + "WHERE username=@username";

                await using MySqlCommand command =
                    new MySqlCommand(comandoSQL, conexao);

                command.Parameters.AddWithValue("@username", username);

                object? resultado =
                    await command.ExecuteScalarAsync();

                if (resultado == null)
                {
                    Console.WriteLine("\"Username\" não encontrado!");

                }
                else // "username" existe.
                {
                    string? palavraPasseHasheadaBD = resultado.ToString();

                    // 04. Verificar se o hash da palavra-passe fornecida é igual
                    //     ao has da palavra-passe guardada na base de dados.
                    if (CompararPasswords(palavraPasseLogin,
                                palavraPasseHasheadaBD!))
                    {
                        Console.WriteLine("Autenticação bem-sucedida! Acesso permitido!");
                    }
                    else
                    {
                        Console.WriteLine("Palavra-passe incorreta. Acesso negado!");
                    }

                } // Fim do else // "username" existe.
                await conexao.CloseAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocorreu um erro na ligação à base de dados: "
                    + ex.Message);
            }
            finally
            {
                Pausa();

            }

        } // Fim da função "AutenticarUtilizador()".


        //**************************************************************
        //* Função "HashPasswordComSCRYPT()".
        //**************************************************************
        private static string HashPasswordComSCRYPT(string password)
        {
            // Parametros de hashing SCRYPT
            //int saltSize = 16; // Tamanho do salt em bytes
            int N = 16384; // Custo de CPU/memória
            int r = 8; // Blocos de memória
            int p = 1; // Paralelismo
            //int hashSize = 32; // Tamanho do hash em bytes (dkLen)

            ScryptEncoder encoderScrypt = new ScryptEncoder(N, r, p);

            string hashedPassword = encoderScrypt.Encode(password);

            return hashedPassword;
        } // Fim da função "HashPasswordComSCRYPT()".


        //**************************************************************
        //* Função "CompararPasswords()".
        //**************************************************************
        private static bool CompararPasswords(string passwordLogin, string hashedPasswordBD)
        {

            // Parametros de hashing SCRYPT
            //int saltSize = 16; // Tamanho do salt em bytes
            int N = 16384; // Custo de CPU/memória
            int r = 8; // Blocos de memória
            int p = 1; // Paralelismo
            //int hashSize = 32; // Tamanho do hash em bytes (dkLen)

            ScryptEncoder encoderScrypt = new ScryptEncoder(N, r, p);

            return encoderScrypt.Compare(passwordLogin, hashedPasswordBD);
        } // Fim da função "CompararPasswords()".


    } // Fim da classe "C190202_Utilizadores_CRUD_MySQL_SCRYPT_Async_Bruna".
} // Fim do "namespace" UFCD5089_Turma04_Console.Cap19_Acesso_SGBD.