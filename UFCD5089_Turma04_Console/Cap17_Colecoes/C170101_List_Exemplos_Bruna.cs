//************************************************************
//* Capítulo 17 - Coleções
//************************************************************
//*
//* Estruturas Homogéneas Dinâmicas
//*
//*     Homogéneas - Os elementos destas estruturas são todos do mesmo
//*                   tipo.
//*
//*     Dinâmicas - O número de elementos da estrutura não é fixo.
//*
//* Coleções em Java/C# - Vetores Homogéneos:
//*
//*     Java - ArrayList
//*     C# - List
//*
//* Outras Coleções:
//*     Pilha  -> Stack -> Last In First Out - LIFO
//*     Fila   -> Queue -> First In First Out - FIFO
//*
//************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFCD5089_Turma04_Console.Cap12_ClassesObjetos;

namespace UFCD5089_Turma04_Console.Cap17_Colecoes
{
    //************************************************************
    //* Classe "Produto"
    //************************************************************
    class Produto
    {
        string nome;
        float preco;

    } // Fim da classe "Produto".


    //************************************************************
    //* Classe "ProdutoII"
    //************************************************************
    class ProdutoII
    {
        string Nome { get; set; }
        float Preço { get; set; }

    } // Fim da classe "ProdutoII".


    //************************************************************
    //* Classe de Arranque da aplicação
    //************************************************************
    internal class C170101_List_Exemplos_Bruna
    {
        //************************************************************
        // Função Principal do Programa
        //************************************************************
        public static void MainC170101(string[] args)
        {
            // 01. Declaração de dois vetores dinâmicos de números inteiros

            List<int> numerosI01 = new List<int>();
            List<Int32> numerosI02 = new List<Int32>();


            // 02. Declaração de dois vetores dinâmicos de números decimais

            List<double> decimaisD01 = new List<double>();
            List<Double> decimaisD02 = new List<Double>();


            // 03. Declaração de dois vetores dinâmicos de cadeias de caracteres

            List<string> cidades01 = new List<string>();
            List<String> cidades02 = new List<String>();


            // 04. Declaração de um vetor dinâmico que agrupa objetos da classe Produto

            List<Produto> produtos = new List<Produto>();


            // 05. Declaração de um vetor dinâmico que agrupa objetos da classe ProdutoII

            List<ProdutoII> produtos02 = new List<ProdutoII>();


            // 06. Declaração de um vetor dinâmico
            //     que agrupa objetos da classe Pessoa

            List<C170100_ClassePessoa_DadosConstSGIIILE_Bruna> pessoas =
                new List<C170100_ClassePessoa_DadosConstSGIIILE_Bruna>();

        } // Fim da Função "Main()".

    } // Fim da Classe "C170101_List_Exemplos_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".