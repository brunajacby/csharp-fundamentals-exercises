//************************************************************
//* Classe N0202_Supermercado
//************************************************************
//* Gestão de um Supermercado
//************************************************************
//* Enunciado:
//*
//* Faça um programa que gere o inventário
//* dos produtos de um supermercado.
//*
//* O programa deve apresentar um menu
//* com as seguintes opções:
//*
//* A. Inserir produto
//* B. Listar produtos
//* C. Pesquisar produto
//* D. Registar venda
//* E. Registar reposição
//* F. Eliminar produto
//* G. Sair do programa.
//*
//* Guarde o programa com o nome
//*      " N0202_Supermercado ".
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap17_Colecoes
{
    class UFCD_PCE_FT170102_Supermercado_Bruna
    {
        //************************************
        //* Função principal
        //************************************
        public static void MainN0202V2(string[] args)
        {
            // 1. Dados locais
            int numOpções = 7;
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos =
                    new List<UFCD_PCE_FT170101_Produto_Bruna>();
            char escolha = '\0';
            bool queroSair = false;


            // 2. Algoritmo
            do
            {
                numOpções = mostraMenu(numOpções);
                escolha = obtemEscolha(escolha, numOpções);
                queroSair = processaEscolha(
                        escolha, produtos,
                        numOpções, queroSair);
            } while (!queroSair);
            despedida();
        } // Fim da função "main()".


        // Funções
        //************************************************
        //* Função: mostraMenu()
        //* Entradas: não tem.
        //* Saidas:   não tem.
        //************************************************
        static int mostraMenu(int numOpções)
        {
            Console.Clear();  // Limpa o ecrã
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("*********************************");
            Console.WriteLine("*                               *");
            Console.WriteLine("*        Supermercado           *");
            Console.WriteLine("*                               *");
            Console.WriteLine("*   A. Inserir produto.         *");
            Console.WriteLine("*   B. Listar produtos.         *");
            Console.WriteLine("*   C. Pesquisar produto.       *");
            Console.WriteLine("*   D. Registar venda.          *");
            Console.WriteLine("*   E. Registar Reposição.      *");
            Console.WriteLine("*   F. Eliminar produto.        *");
            Console.WriteLine("*   G. Sair do programa.        *");
            Console.WriteLine("*                               *");
            Console.WriteLine("*********************************");
            Console.WriteLine();
            return numOpções;
        }  // Fim da função "mostraMenu()".

        //************************************************
        //* Função: obterEscolha()
        //* Entradas: escolha - caractere.
        //* Saidas:   escolha - caractere.
        //************************************************
        static char obtemEscolha(char escolha, int numOpções)
        {

            Console.Write("Qual a sua escolha (A-"
                + (char)(64 + numOpções) + ")? ");
            string resposta = Console.ReadLine();
            if (resposta.Length > 0)
            {
                escolha = resposta[0];
            }
            else
            {
                escolha = 'Z';
            }
            return escolha;
        } // Fim da função "obterEscolha()".


        //************************************************
        //* Função: processaEscolha()
        //* Entradas: escolha - caractere.
        //*           produtos - vetor de produtos.
        //*           NUMLUGARES - número de elementos.
        //*           queroSair - bool.
        //* Saída(s): queroSair - bool.
        //************************************************
        static bool processaEscolha(
                char escolha,
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos,
                int numOpções,
                bool queroSair
                )
        {
            switch (escolha)
            {
                case 'A':
                case 'a':
                    inserirProduto(produtos); break;
                case 'B':
                case 'b':
                    if (produtos.Count > 0)
                        listarProdutos(produtos);
                    else
                    {
                        Console.WriteLine("Não existem " +
                            "produtos!");
                        pausa();
                    }
                    break;
                case 'C':
                case 'c':
                    if (produtos.Count > 0)
                        pesquisarProduto(produtos);
                    else
                    {
                        Console.WriteLine("Não existem " +
                            "produtos!");
                        pausa();
                    }
                    break;
                case 'D':
                case 'd':
                    if (produtos.Count > 0)
                        registarVenda(produtos);
                    else
                    {
                        Console.WriteLine("Não existem " +
                            "produtos!");
                        pausa();
                    }
                    break;
                case 'E':
                case 'e':
                    if (produtos.Count > 0)
                        registarReposição(produtos);
                    else
                    {
                        Console.WriteLine("Não existem " +
                            "produtos!");
                        pausa();
                    }
                    break;
                case 'F':
                case 'f':
                    if (produtos.Count > 0)
                        eliminarProduto(produtos);
                    else
                    {
                        Console.WriteLine("Não existem " +
                            "produtos!");
                        pausa();
                    }
                    break;
                case 'G':
                case 'g':
                    queroSair = sairDoPrograma(queroSair);
                    break;
                default:
                    escolhaInvalida(numOpções);
                    break;
            } // Fim do "switch"

            return queroSair;
        } // Fim da função "processaEscolha()".

        //************************************************
        //* Função: inserirProduto()
        //* Entradas: produtos - vetor de produtos.
        //* Saidas:   não tem.
        //************************************************
        static void inserirProduto(
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos
                )
        {
            Console.WriteLine("Inserção de produto: ");
            UFCD_PCE_FT170101_Produto_Bruna produto =
                new UFCD_PCE_FT170101_Produto_Bruna();
            produto.leTudoProduto();
            produto.mostraTudoProduto();
            produtos.Add(produto);
            Console.WriteLine("Produto inserido " +
                "com sucesso!!");
            pausa();
        } // Fim da "inserirProduto()".


        //************************************************
        //* Função: listarProdutos()
        //* Entradas: produtos - vetor de produtos.
        //* Saidas:   não tem.
        //************************************************
        static void listarProdutos(
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos
                )
        {
            Console.WriteLine("Listagem dos produtos");
            for (int cProduto = 0;
                    cProduto < produtos.Count;
                    cProduto++)
            {
                Console.WriteLine("-> Produto "
                        + (cProduto + 1) + ": ");
                produtos[cProduto].mostraTudoProduto();
                Console.WriteLine();
            } // Fim do ciclo "for".
            pausa();
        } // Fim da "listarProdutos()".


        /**
         * Converte um objecto da classe numa
         * cadeia de caracteres,
         * redefinindo/"overriding" a função
         * "toString()" herdada em cada classe Java.
         */
        public String toString(List<UFCD_PCE_FT170101_Produto_Bruna> produtos)
        {
            return "Produtos: "
                    + produtos.ToString()
                    ;
        }

        /**
        * Converte um objecto da classe numa
        * cadeia de caracteres,
        * separadas por virgulas
        *
        */
        public String toStringII(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos)
        {
            StringBuilder str = new StringBuilder("");

            // Traversing the List
            foreach (UFCD_PCE_FT170101_Produto_Bruna produto in produtos)
            {

                // Each element in List is appended
                // followed by comma
                str.Append(produto).Append(",");
            }

            // StringBuffer to String conversion
            String commaseparatedlist = str.ToString();

            // By following condition you can remove the last
            // comma
            if (commaseparatedlist.Length > 0)
                commaseparatedlist
                    = commaseparatedlist.Substring(
                        0, commaseparatedlist.Length - 1);

            return commaseparatedlist;
        } // Fim da função.

        //************************************************
        //* Função: pesquisarProduto()
        //* Entradas: produtos - vetor de produtos.
        //* Saidas:   não tem.
        //************************************************
        static void pesquisarProduto(
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos
                )
        {
            // 1. Dados
            char escolha = '\0';
            bool queroVoltar = false;
            int numOpções = 4;
            char operação = 'P';

            // 2. Algoritmo
            Console.WriteLine("Pesquisa de produtos");
            Console.WriteLine();

            do
            {
                mostraSubMenu(numOpções);
                escolha = obtemEscolha(escolha, numOpções);
                queroVoltar = processaEscolhaSub(escolha,
                            produtos, numOpções, operação,
                            queroVoltar);
            } while (!queroVoltar);

        } // Fim da "pesquisarProduto()".

        //************************************************
        //* Função: mostraSubMenu()
        //* Entradas: não tem.
        //* Saidas:   não tem.
        //************************************************
        static void mostraSubMenu(int numOpções)
        {
            Console.Clear();  // Limpa o ecrã
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("*********************************");
            Console.WriteLine("*                               *");
            Console.WriteLine("*     Pesquisa de Produto       *");
            Console.WriteLine("*                               *");
            Console.WriteLine("*  A. Por posição de entrada.   *");
            Console.WriteLine("*  B. Por código de produto.    *");
            Console.WriteLine("*  C. Por designação.           *");
            Console.WriteLine("*  D. Voltar ao menu anterior.  *");
            Console.WriteLine("*                               *");
            Console.WriteLine("*********************************");
            Console.WriteLine();

        }  // Fim da função "mostraMenu()".

        //************************************************
        //* Função: processaEscolhaSub()
        //* Entradas: escolha - caractere.
        //*           produtos - vetor de produtos.
        //*           queroVoltar - bool.
        //* Saída(s): queroVoltar - bool.
        //************************************************
        static bool processaEscolhaSub(
                char escolha,
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos,
                int numOpções, char op,
                bool queroVoltar
                )
        {
            int numProduto = produtos.Count + 1;

            switch (escolha)
            {
                case 'A':
                case 'a': // A. Por posição de entrada
                    numProduto =
                        pesquisarProdutoPos(produtos);
                    break;
                case 'B':
                case 'b':  // B. Por código de produto
                    numProduto =
                        pesquisarProdutoCod(produtos);
                    break;
                case 'C':
                case 'c':  // C. Por designação
                    numProduto =
                        pesquisarProdutoDes(produtos);
                    break;
                case 'D':
                case 'd':
                    queroVoltar =
                        voltarAoMenuAnterior(queroVoltar);
                    break;
                default:
                    escolhaInvalida(numOpções);
                    break;
            } // Fim do "switch"

            if ((op == 'E' || op == 'e')
                && (numProduto >= 0 && numProduto < produtos.Count))
            {

                char resposta = '\0';
                Console.Write("Tem a certeza que "
                    + "quer eliminar o produto " +
                    +(numProduto + 1) + " (S/N)? ");
                string respostaS = Console.ReadLine();
                if (respostaS.Length > 0)
                {
                    resposta = respostaS[0];
                    if (resposta == 'S' || resposta == 's')
                        produtos.RemoveAt(numProduto);
                }
            }
            return queroVoltar;
        } // Fim da função "processaEscolha()".


        //************************************************
        //* Função: pesquisarProdutoPos()
        //* Entradas: produtos - vetor de produtos.
        //* Saída(s): não tem.
        //************************************************
        static int pesquisarProdutoPos(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos
            )
        {

            int numProduto = 0;

            Console.WriteLine("Pesquisa de Produtos "
                    + "por Posição:");
            do
            {
                Console.Write("Qual é o número de produto "
                    + "que quer consultar (1-"
                    + produtos.Count + ")? ");
                // Falta Excepção
                numProduto =
                    Convert.ToInt32(Console.ReadLine());
                if (numProduto < 1 ||
                    numProduto > produtos.Count)
                    Console.WriteLine("Número de produto " +
                                "fora "
                            + "permitida!");
            } while (numProduto < 1 ||
                    numProduto > produtos.Count);

            produtos[numProduto - 1].mostraTudoProduto();
            pausa();
            return (numProduto - 1);
        }   // Fim da função "pesquisarProdutoPos()".

        //************************************************
        //* Função: pesquisarProdutoCod()
        //* Entradas: produtos - vetor de produtos.
        //* Saída(s): não tem.
        //************************************************
        static int pesquisarProdutoCod(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos
            )
        {

            int codProduto = 0;
            bool encontrouProduto = false;
            int numProduto = 0;

            Console.WriteLine("Pesquisa de Produtos "
                    + "por Código de produto:");
            Console.Write("Qual é o código de produto "
                    + "que quer consultar? ");
            // Falta Excepção
            codProduto =
                Convert.ToInt32(Console.ReadLine());

            for (int cProduto = 0;
                    cProduto < produtos.Count &&
                    !encontrouProduto;
                    cProduto++)
            {
                if (codProduto ==
                    produtos[cProduto].CodProduto)
                {
                    encontrouProduto = true;
                    produtos[cProduto].mostraTudoProduto();
                    numProduto = cProduto;
                }
                Console.WriteLine();
            } // Fim do ciclo "for".
            pausa();
            if (encontrouProduto)
                return (numProduto);
            else
                return (produtos.Count + 1);
        }   // Fim da função "pesquisarProdutoCod()".


        //************************************************
        //* Função: pesquisarProdutoDes()
        //* Entradas: produtos - vetor de produtos.
        //* Saída(s): não tem.
        //************************************************
        static int pesquisarProdutoDes(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos
            )
        {

            String designação = "";
            bool encontrouProduto = false;
            int numProduto = 0;

            Console.WriteLine("Pesquisa de Produtos "
                    + "por Designação:");
            Console.Write("Qual é o designação de produto "
                    + "que quer consultar? ");
            designação = Console.ReadLine();


            for (int cProduto = 0;
                    cProduto < produtos.Count;
                    cProduto++)
            {
                if (
                designação.Equals(
                    produtos[cProduto].Designacao,
                    StringComparison.InvariantCultureIgnoreCase)
                )
                {
                    encontrouProduto = true;
                    produtos[cProduto].mostraTudoProduto();
                    numProduto = cProduto;
                }
                Console.WriteLine();
            } // Fim do ciclo "for".
            pausa();
            if (encontrouProduto)
                return (numProduto);
            else
                return (produtos.Count + 1);

        }   // Fim da função "pesquisarProdutoCod()".

        //************************************************
        //* Função: voltarAoMenuAnterior()
        //* Entradas: queroVoltar - bool.
        //* Saidas:   queroVoltar - bool.
        //************************************************
        static bool voltarAoMenuAnterior(bool queroVoltar)
        {

            char resposta = '\0';
            Console.Write("Tem a certeza que quer voltar(S/N)? ");
            string respostaS = Console.ReadLine();
            if (respostaS.Length > 0)
            {
                resposta = respostaS[0];
                if (resposta == 'S' || resposta == 's')
                    queroVoltar = true;
            }
            return queroVoltar;
        } // Fim da função "voltarAoMenuAnterior()".



        //************************************************
        //* Função: registarVenda()
        //* Entradas: produtos - vetor de produtos.
        //* Saída(s): não tem.
        //************************************************
        static void registarVenda(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos
            )
        {

            int numProduto = 0;

            Console.WriteLine("Registar venda:");
            do
            {
                Console.Write("Qual é o número de produto "
                    + "que quer consultar (1-"
                    + produtos.Count + ")? ");
                // Falta Excepção
                numProduto =
                    Convert.ToInt32(Console.ReadLine());
                //Console.ReadLine();
                if (numProduto < 1
                    || numProduto > produtos.Count)
                    Console.WriteLine("Número de produto fora "
                            + "permitida!");
            } while (numProduto < 1 || numProduto > produtos.Count);
            Console.WriteLine();
            produtos[numProduto - 1].mostraTudoProduto();
            Console.WriteLine();
            Console.Write("Quantas unidades foram vendidas? ");
            // Falta Excepção
            int numUnidades =
                Convert.ToInt32(Console.ReadLine());
            if (numUnidades <=
                produtos[numProduto - 1].NumUnidades)
            {
                produtos[numProduto - 1].NumUnidades =
                produtos[numProduto - 1].NumUnidades - numUnidades;
                Console.WriteLine();
                produtos[numProduto - 1].mostraTudoProduto();
                Console.WriteLine("Operação concluida " +
                                "com sucesso!");
            }
            else
                Console.WriteLine("Número inserido " +
                        "excede unidades em 'stock'!");
            pausa();
        }   // Fim da função "registarVenda()".


        //************************************************
        //* Função: registarReposição()
        //* Entradas: produtos - vetor de produtos.
        //* Saída(s): não tem.
        //************************************************
        static void registarReposição(
            List<UFCD_PCE_FT170101_Produto_Bruna> produtos
            )
        {

            int numProduto = 0;

            Console.WriteLine("Registar reposição:");
            do
            {
                Console.Write("Qual é o número de produto "
                    + "que quer consultar (1-"
                    + produtos.Count + ")? ");
                // Falta Excepção
                numProduto = Convert.ToInt32(
                    Console.ReadLine()); //Console.ReadLine();
                if (numProduto < 1
                    || numProduto > produtos.Count)
                    Console.WriteLine("Número de produto fora "
                            + "permitida!");
            } while (numProduto < 1 || numProduto > produtos.Count);
            Console.WriteLine();
            produtos[numProduto - 1].mostraTudoProduto();
            Console.WriteLine();
            Console.Write("Quantas unidades foram repostas? ");
            // Falta Excepção
            int numUnidades =
                Convert.ToInt32(Console.ReadLine());
            produtos[numProduto - 1].NumUnidades =
              produtos[numProduto - 1].NumUnidades + numUnidades;
            Console.WriteLine();
            produtos[numProduto - 1].mostraTudoProduto();
            Console.WriteLine("Operação concluida com sucesso!");
            pausa();
        }   // Fim da função "registarReposição()".


        //************************************************
        //* Função: eliminarProduto()
        //* Entradas: produtos - vetor de produtos.
        //* Saidas:   não tem.
        //************************************************
        static void eliminarProduto(
                List<UFCD_PCE_FT170101_Produto_Bruna> produtos
                )
        {
            // 1. Dados
            char escolha = '\0';
            bool queroVoltar = false;
            int numOpções = 4;
            char operação = 'E';

            // 2. Algoritmo
            Console.WriteLine("Eliminar produtos");
            Console.WriteLine();

            do
            {
                mostraSubMenu(numOpções);
                escolha = obtemEscolha(escolha, numOpções);
                queroVoltar = processaEscolhaSub(escolha,
                            produtos, numOpções, operação,
queroVoltar);
            } while (!queroVoltar);

        } // Fim da "eliminarProduto()".

        //************************************************
        //* Função: sairDoPrograma()
        //* Entradas: queroSair - bool.
        //* Saidas:   queroSair - bool.
        //************************************************
        static bool sairDoPrograma(bool queroSair)
        {

            char resposta = '\0';
            Console.Write("Tem a certeza que quer sair (S/N)? ");
            string respostaS = Console.ReadLine();
            if (respostaS.Length > 0)
            {
                resposta = respostaS[0];
                if (resposta == 'S' || resposta == 's')
                    queroSair = true;
            }
            return queroSair;
        } // Fim da função "sairDoPrograma()".

        //************************************************
        //* Função: escolhaInvalida()
        //* Entradas: não tem.
        //* Saidas:   não tem.
        //************************************************
        static void escolhaInvalida(int numOpções)
        {
            Console.WriteLine("Escolha inválida!");
            Console.WriteLine("Escolhas de A a "
                + (char)((int)'A' - 1 + numOpções) + "!");
            pausa();
        } // Fim da função "escolhaInvalida()".

        //************************************************
        //* Função: despedida()
        //* Entradas: não tem.
        //* Saidas:   não tem.
        //************************************************
        static void despedida()
        {
            Console.Write("\nObrigado por ter usado o nosso");
            Console.WriteLine(" programa. Volte sempre!");
        } // Fim da função "despedida()".

        //************************************************
        //* Função: pausa()
        //* Entradas: não tem.
        //* Saidas:   não tem.
        //************************************************
        static void pausa()
        {

            Console.Write("\nPrima uma tecla para continuar ...");
            Console.ReadLine();
        } // Fim da função "pausa()".
    } // Fim da classe.
} // Fim do "namespace".