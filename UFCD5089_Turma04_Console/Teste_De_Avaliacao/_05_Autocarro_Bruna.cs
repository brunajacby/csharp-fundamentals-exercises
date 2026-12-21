using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Teste_De_Avaliacao
{
    internal class _05_Autocarro_Bruna
    {
        // 01. Dados
        const int NUMFILAS = 7;
        const int LUGARESPORFILA = 4;

        // Estados dos lugares
        const char LIVRE = 'L';
        const char RESERVADO = 'R';
        const char OCUPADO = 'O';

        // Função principal do programa
        static void Maint05(string[] args)
        {
            // 02. Dados
            // Matrizes para guardar os nomes, passaportes e estados dos lugares
            string[,] nomes = new string[NUMFILAS, LUGARESPORFILA];
            string[,] passaportes = new string[NUMFILAS, LUGARESPORFILA];
            char[,] estados = new char[NUMFILAS, LUGARESPORFILA];

            // Vetor com os nomes das filas
            string[] nomesFilas = new string[NUMFILAS];

            // 03. Inicialização dos lugares
            for (int fila = 0; fila < NUMFILAS; fila++)
            {
                nomesFilas[fila] = "Fila " + (fila + 1);

                for (int lugar = 0; lugar < LUGARESPORFILA; lugar++)
                {
                    nomes[fila, lugar] = "";
                    passaportes[fila, lugar] = "";
                    estados[fila, lugar] = LIVRE;
                }
            }

            // Variável para controlar a saída do programa
            bool sair = false;

            // 04. Ciclo principal do programa
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;

                // 04.01 Apresentar o menu
                Console.WriteLine("*************************************");
                Console.WriteLine("*          AUTOCARRO GEST           *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*  1. Listar lugares                *");
                Console.WriteLine("*  2. Reservar lugar                *");
                Console.WriteLine("*  3. Marcar lugar                  *");
                Console.WriteLine("*  4. Libertar lugar                *");
                Console.WriteLine("*  5. Chegada ao destino            *");
                Console.WriteLine("*  6. Sair do programa              *");
                Console.WriteLine("*                                   *");
                Console.WriteLine("*************************************");

                // 04.02 Obter a escolha do utilizador
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nEscolha uma opção (1-6): ");
                string opcao = Console.ReadLine();

                // 04.03 Processar a escolha
                switch (opcao)
                {
                    // -------------------------------------------------
                    // OPÇÃO 1 - LISTAR LUGARES
                    // -------------------------------------------------
                    case "1":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\nLISTAGEM DOS LUGARES\n");

                        // Percorrer todas as filas
                        for (int fila = 0; fila < NUMFILAS; fila++)
                        {
                            Console.WriteLine(nomesFilas[fila] + ":");

                            // Percorrer os lugares de cada fila
                            for (int lugar = 0; lugar < LUGARESPORFILA; lugar++)
                            {
                                Console.Write($"  Lugar {fila + 1}.{lugar + 1}: ");

                                // Verificar o estado do lugar
                                if (estados[fila, lugar] == LIVRE)
                                {
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("Livre");
                                }
                                else if (estados[fila, lugar] == RESERVADO)
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine(
                                        $"Reservado - {nomes[fila, lugar]} " +
                                        $"(Passaporte: {passaportes[fila, lugar]})");
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine(
                                        $"Ocupado - {nomes[fila, lugar]} " +
                                        $"(Passaporte: {passaportes[fila, lugar]})");
                                }

                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }

                        // Pausa
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;


                    // -------------------------------------------------
                    // OPÇÃO 2 - RESERVAR LUGAR
                    // -------------------------------------------------
                    case "2":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\nRESERVA DE LUGAR\n");

                        int filaReserva;
                        int lugarReserva;

                        // Pedir uma fila válida
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Fila (1-{NUMFILAS}): ");
                            int.TryParse(Console.ReadLine(), out filaReserva);

                            if (filaReserva < 1 || filaReserva > NUMFILAS)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (filaReserva < 1 || filaReserva > NUMFILAS);

                        // Pedir um lugar válido
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Lugar (1-{LUGARESPORFILA}): ");
                            int.TryParse(Console.ReadLine(), out lugarReserva);

                            if (lugarReserva < 1 || lugarReserva > LUGARESPORFILA)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (lugarReserva < 1 || lugarReserva > LUGARESPORFILA);

                        // Passar para os índices das matrizes
                        filaReserva--;
                        lugarReserva--;

                        // Verificar se o lugar está livre
                        if (estados[filaReserva, lugarReserva] != LIVRE)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("O lugar não está livre.");
                        }
                        else
                        {
                            // Pedir o nome do passageiro
                            string nomeReserva;

                            do
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write("Nome do passageiro: ");
                                nomeReserva = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(nomeReserva))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Este campo é obrigatório.");
                                }

                            } while (string.IsNullOrWhiteSpace(nomeReserva));

                            // Pedir o número do passaporte
                            string passaporteReserva;

                            do
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write("Número do passaporte: ");
                                passaporteReserva = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(passaporteReserva))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Este campo é obrigatório.");
                                }

                            } while (string.IsNullOrWhiteSpace(passaporteReserva));

                            // Guardar os dados da reserva
                            nomes[filaReserva, lugarReserva] = nomeReserva;
                            passaportes[filaReserva, lugarReserva] = passaporteReserva;
                            estados[filaReserva, lugarReserva] = RESERVADO;

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Lugar reservado com sucesso!");
                        }

                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;


                    // -------------------------------------------------
                    // OPÇÃO 3 - MARCAR LUGAR
                    // -------------------------------------------------
                    case "3":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\nMARCAÇÃO DE LUGAR\n");

                        int filaMarca;
                        int lugarMarca;

                        // Pedir uma fila válida
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Fila (1-{NUMFILAS}): ");
                            int.TryParse(Console.ReadLine(), out filaMarca);

                            if (filaMarca < 1 || filaMarca > NUMFILAS)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (filaMarca < 1 || filaMarca > NUMFILAS);

                        // Pedir um lugar válido
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Lugar (1-{LUGARESPORFILA}): ");
                            int.TryParse(Console.ReadLine(), out lugarMarca);

                            if (lugarMarca < 1 || lugarMarca > LUGARESPORFILA)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (lugarMarca < 1 || lugarMarca > LUGARESPORFILA);

                        // Passar para os índices das matrizes
                        filaMarca--;
                        lugarMarca--;

                        // Verificar o estado do lugar
                        if (estados[filaMarca, lugarMarca] == OCUPADO)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("O lugar já está ocupado.");
                        }
                        else if (estados[filaMarca, lugarMarca] == RESERVADO)
                        {
                            // Se estiver reservado, pedir confirmação
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine(
                                $"Lugar reservado por {nomes[filaMarca, lugarMarca]}.");

                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("Confirme o número do passaporte: ");
                            string passaporte = Console.ReadLine();

                            // Confirmar o passaporte
                            // (compara em maiúsculas para aceitar "ab123" e "AB123")
                            if (passaporte.ToUpper() == passaportes[filaMarca, lugarMarca].ToUpper())
                            {
                                estados[filaMarca, lugarMarca] = OCUPADO;

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Lugar marcado com sucesso!");
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine(
                                    "O passaporte não corresponde à reserva.");
                            }
                        }
                        else
                        {
                            // Se estiver livre, pedir os dados do passageiro

                            // Pedir o nome do passageiro
                            string nomeMarca;

                            do
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write("Nome do passageiro: ");
                                nomeMarca = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(nomeMarca))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Este campo é obrigatório.");
                                }

                            } while (string.IsNullOrWhiteSpace(nomeMarca));

                            // Pedir o número do passaporte
                            string passaporteMarca;

                            do
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write("Número do passaporte: ");
                                passaporteMarca = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(passaporteMarca))
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Este campo é obrigatório.");
                                }

                            } while (string.IsNullOrWhiteSpace(passaporteMarca));

                            // Guardar os dados e marcar o lugar como ocupado
                            nomes[filaMarca, lugarMarca] = nomeMarca;
                            passaportes[filaMarca, lugarMarca] = passaporteMarca;
                            estados[filaMarca, lugarMarca] = OCUPADO;

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Lugar marcado com sucesso!");
                        }

                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;


                    // -------------------------------------------------
                    // OPÇÃO 4 - LIBERTAR LUGAR
                    // -------------------------------------------------
                    case "4":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\nLIBERTAÇÃO DE LUGAR\n");

                        int filaLivre;
                        int lugarLivre;

                        // Pedir uma fila válida
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Fila (1-{NUMFILAS}): ");
                            int.TryParse(Console.ReadLine(), out filaLivre);

                            if (filaLivre < 1 || filaLivre > NUMFILAS)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (filaLivre < 1 || filaLivre > NUMFILAS);

                        // Pedir um lugar válido
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write($"Lugar (1-{LUGARESPORFILA}): ");
                            int.TryParse(Console.ReadLine(), out lugarLivre);

                            if (lugarLivre < 1 || lugarLivre > LUGARESPORFILA)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Valor inválido.");
                            }

                        } while (lugarLivre < 1 || lugarLivre > LUGARESPORFILA);

                        // Passar para os índices das matrizes
                        filaLivre--;
                        lugarLivre--;

                        // Verificar se o lugar está livre
                        if (estados[filaLivre, lugarLivre] == LIVRE)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("O lugar já está livre.");
                        }
                        else
                        {
                            // Apagar os dados do passageiro
                            nomes[filaLivre, lugarLivre] = "";
                            passaportes[filaLivre, lugarLivre] = "";
                            estados[filaLivre, lugarLivre] = LIVRE;

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Lugar libertado com sucesso!");
                        }

                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;


                    // -------------------------------------------------
                    // OPÇÃO 5 - CHEGADA AO DESTINO
                    // -------------------------------------------------
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("\nConfirma a chegada ao destino (S/N)? ");
                        string resposta = Console.ReadLine();

                        if (resposta == "S" || resposta == "s")
                        {
                            // Todos os passageiros saem do autocarro.
                            // Por isso, todos os lugares ficam livres.
                            for (int fila = 0; fila < NUMFILAS; fila++)
                            {
                                for (int lugar = 0; lugar < LUGARESPORFILA; lugar++)
                                {
                                    nomes[fila, lugar] = "";
                                    passaportes[fila, lugar] = "";
                                    estados[fila, lugar] = LIVRE;
                                }
                            }

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nChegámos ao destino!");
                            Console.WriteLine("Todos os passageiros saíram.");
                            Console.WriteLine("Todos os lugares foram libertados.");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Operação cancelada.");
                        }

                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;


                    // -------------------------------------------------
                    // OPÇÃO 6 - SAIR DO PROGRAMA
                    // -------------------------------------------------
                    case "6":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("\nTem a certeza que quer sair (S/N)? ");
                        string sairResposta = Console.ReadLine();

                        if (sairResposta == "S" || sairResposta == "s")
                        {
                            sair = true;
                        }

                        break;


                    // -------------------------------------------------
                    // OPÇÃO INVÁLIDA
                    // -------------------------------------------------
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nOpção inválida.");

                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("\nPrima <ENTER> para continuar...");
                        Console.ReadLine();
                        break;
                }

            } while (!sair);

            // 05. Mensagem final
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nObrigado por usar o programa!");
            Console.WriteLine("Boa viagem!");
            Console.ResetColor();

        } // Fim da função Main.
    } // Fim da classe.
} // Fim do namespace.