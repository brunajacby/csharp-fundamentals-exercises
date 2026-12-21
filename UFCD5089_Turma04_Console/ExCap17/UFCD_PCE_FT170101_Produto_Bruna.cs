//************************************************
//* Classe Produto
//************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap17_Colecoes
{
    class UFCD_PCE_FT170101_Produto_Bruna
    {

        // 1. Dados (campos, atributos, propriedades)
        private int codProduto;
        private String designacao;
        private float quantidadeUnidade;
        private String unidade;
        private int numUnidades;
        private float preco;
        private float taxaIVA;
        private String dataValidade;
        private String seccao;
        private bool precisaFrio;

        // 2.  Funções da classe ou métodos
        // 2.1 Construtores
        //     Funções Construtoras ou Métodos
        //                         Construtores
        // - As funções construtoras servem para
        // inicializar os dados de um objeto.
        // - As funções construtoras têm o mesmo nome
        // da classe.

        /**
         * Consrutor sem argumentos.
         */

        public UFCD_PCE_FT170101_Produto_Bruna()
        {
            codProduto = 0;
            designacao = "";
            quantidadeUnidade = 0;
            unidade = "";
            numUnidades = 0;
            preco = 0;
            taxaIVA = 0;
            dataValidade = "";
            seccao = "";
            precisaFrio = false;
        } // Fim da função.

        // Construtor com dois argumentos
        public UFCD_PCE_FT170101_Produto_Bruna(int codP, String d)
        {
            codProduto = codP; designacao = d;
            quantidadeUnidade = 0; unidade = "";
            numUnidades = 0; preco = 0;
            taxaIVA = 0; dataValidade = "";
            seccao = ""; precisaFrio = false;
        } // Fim da função.

        // Construtor com cinco argumentos
        public UFCD_PCE_FT170101_Produto_Bruna(int codP, String d, float qU,
               String unid, int numU)
        {
            codProduto = codP; designacao = d;
            quantidadeUnidade = qU; unidade = unid;
            numUnidades = numU; preco = 0;
            taxaIVA = 0; dataValidade = "";
            seccao = ""; precisaFrio = false;
        } // Fim da função.

        // Construtor com seis argumentos
        public UFCD_PCE_FT170101_Produto_Bruna(int codP, String d, float qU,
              String unid, int numU, String dV)
        {
            codProduto = codP; designacao = d;
            quantidadeUnidade = qU; unidade = unid;
            numUnidades = numU; preco = 0;
            taxaIVA = 0; dataValidade = dV;
            seccao = "";
            precisaFrio = false;
        } // Fim da função.

        // Construtor com oito argumentos
        public UFCD_PCE_FT170101_Produto_Bruna(int codP, String d, float qU,
              String unid, int numU, String dV,
              float p, float tIVA)
        {
            codProduto = codP; designacao = d;
            quantidadeUnidade = qU; unidade = unid;
            numUnidades = numU; preco = p;
            taxaIVA = tIVA; dataValidade = dV;
            seccao = ""; precisaFrio = false;
        } // Fim da função.

        // Construtor com todos os argumentos
        public UFCD_PCE_FT170101_Produto_Bruna(int codP, String d, float qU,
              String unid, int numU,
              float p, float tIVA, String dV, String sec,
               bool pFrio)
        {
            codProduto = codP; designacao = d;
            quantidadeUnidade = qU; unidade = unid;
            numUnidades = numU; preco = p; taxaIVA = tIVA;
            dataValidade = dV;
            seccao = sec;
            precisaFrio = pFrio;
        } // Fim da função.

        // 2.2 Função Destrutora
        //     Função chamada antes da eliminação do
        //     objeto. Tem o mesmo nome da classe.
        // Não existem em Java/C#.

        // 2.3 Funções "Setters"
        //     Funções de atribuição de valores a
        //     cada um dos dados do objeto.
        //     Pode-se inserir código de validação.

        // 2.4 Funções "Getters"
        //     Funções de obtenção de valores de
        //     cada um dos dados do objeto.
        // Pode-se inserir código de verificação de acesso

        // Na versão mais recente do C#, estas
        // versões são definidas como propriedades.
        // A propriedade deve ter o mesmo nome
        // que o dado mas inicia com letra
        // maiúscula.

        public int CodProduto   // proriedade - "property"
        {
            get { return codProduto; }
            set { codProduto = value; }
        }


        public string Designacao   // proriedade - "property"
        {
            get { return designacao; }
            set { designacao = value; }
        }

        public float QuantidadeUnidade     // proriedade - "property"
        {
            get { return quantidadeUnidade; }
            set { quantidadeUnidade = value; }
        }

        public string Unidade   // proriedade - "property"
        {
            get { return unidade; }
            set { unidade = value; }
        }


        public int NumUnidades   // proriedade - "property"
        {
            get { return numUnidades; }
            set { numUnidades = value; }
        }

        public float Preco   // proriedade - "property"
        {
            get { return preco; }
            set { preco = value; }
        }

        public float TaxaIVA  // proriedade - "property"
        {
            get { return taxaIVA; }
            set { taxaIVA = value; }
        }

        public string DataValidade   // proriedade - "property"
        {
            get { return dataValidade; }
            set { dataValidade = value; }
        }

        public string Seccao   // proriedade - "property"
        {
            get { return seccao; }
            set { seccao = value; }
        }
        public bool PrecisaFrio   // proriedade - "property"
        {
            get { return precisaFrio; }
            set { precisaFrio = value; }
        }

        // 2.5 Funções de Leitura

        public void leCodProduto()
        {

            Console.Write("Insira o código do produto: ");
            try
            {
                CodProduto =
                    Convert.ToInt32(Console.ReadLine());
            }
            catch (System.FormatException e)
            {
                Console.WriteLine(e.Message);
            }

        } // Fim da função.

        public void leDesignacao()
        {

            Console.Write("Insira a designação do produto: ");
            Designacao = Console.ReadLine();
        } // Fim da função.


        public void leUnidade()
        {

            Console.Write("Insira a unidade de medida por "
                + "produto (litro, kilo, metro): ");
            Unidade = Console.ReadLine();
        } // Fim da função.

        public void leQuantidadeUnidade()
        {

            Console.Write("Insira a quantidade por "
                    + "unidade de produto: ");
            try
            {
                QuantidadeUnidade =
                (float)Convert.ToDouble(Console.ReadLine());
            }
            catch (System.FormatException e)
            {
                Console.WriteLine(e.Message);
            }

        } // Fim da função.

        public void leNumUnidades()
        {

            Console.Write("Insira o número de unidades: ");

            try
            {
                NumUnidades =
                    Convert.ToInt32(Console.ReadLine());
            }
            catch (System.FormatException e)
            {
                Console.WriteLine(e.Message);
            }

        } // Fim da função.

        public void lePreco()
        {

            Console.Write("Insira o preço por "
                    + "unidade de produto: ");
            try
            {
                Preco =
                (float)Convert.ToDouble(Console.ReadLine());
            }
            catch (System.FormatException e)
            {
                Console.WriteLine(e.Message);
            }

        } // Fim da função.

        public void leTaxaIVA()
        {

            Console.Write("Insira a taxa de IVA "
                    + "do produto (%): ");

            try
            {
                TaxaIVA =
(float)Convert.ToDouble(Console.ReadLine());
            }
            catch (System.FormatException e)
            {
                Console.WriteLine(e.Message);
            }


        } // Fim da função.


        public void leDataValidade()
        {

            Console.Write("Insira a data de validade do produto: ");
            DataValidade = Console.ReadLine();
        } // Fim da função.

        public void leSeccao()
        {

            Console.Write("Insira a secção do produto: ");
            Seccao = Console.ReadLine();
        } // Fim da função.

        public void lePrecisaFrio()
        {

            char letra = '\0';
            Console.Write("O produto precisa de frio (S/N)? ");
            string resposta = Console.ReadLine();
            if (resposta.Length > 0)
            {
                letra = resposta[0];
                if (letra == 'S' || letra == 's')
                    PrecisaFrio = true;
            }
            else
                PrecisaFrio = false;
        } // Fim da função.

        public void leTudoProduto()
        {
            Console.Write("\nRecolha dos dados de um Produto: " + "\n");
            leCodProduto(); leDesignacao();
            leUnidade(); leQuantidadeUnidade();
            leNumUnidades(); lePreco();
            leTaxaIVA(); leDataValidade(); leSeccao();
            lePrecisaFrio();
        } // Fim da função.

        // 2.6 Funções de Escrita
        public void mostraCodProduto()
        {
            Console.Write("Código do Produto: "
                + CodProduto + "." + "\n");
        } // Fim da função.

        public void mostraDesignacao()
        {
            Console.Write("Designação: "
                + Designacao + "." + "\n");
        } // Fim da função.

        public void mostraUnidade()
        {
            Console.Write("Unidade: "
                + Unidade + "." + "\n");
        } // Fim da função.

        public void mostraQuantidadeUnidade()
        {
            Console.Write("Quantidade por unidade: "
                + QuantidadeUnidade + " "
                + Unidade + "(s)." + "\n");
        } // Fim da função.

        public void mostraNumUnidades()
        {
            Console.Write("Número de unidades: "
                + NumUnidades + "." + "\n");
        } // Fim da função.

        public void mostraPreco()
        {
            Console.Write("Preço: "
                + Preco + " euro(s)." + "\n");
        } // Fim da função.

        public void mostraTaxaIVA()
        {
            Console.Write("Taxa de IVA: "
                + TaxaIVA + "%." + "\n");
        } // Fim da função.

        public void mostraDataValidade()
        {
            Console.Write("Data de Validade: "
                + DataValidade + "." + "\n");
        } // Fim da função.

        public void mostraSeccao()
        {
            Console.Write("Secção: "
                    + Seccao + "." + "\n");
        } // Fim da função.

        public void mostraPrecisaFrio()
        {
            Console.Write("Precisa de frio? ");
            if (PrecisaFrio)
                Console.Write("Sim.");

            else
                Console.Write("Não.");
            Console.Write("\n");
        } // Fim da função.

        public void mostraTudoProduto()
        {
            Console.Write("\nApresentação dos dados "
                    + "de um produto: " + "\n");
            mostraCodProduto(); mostraDesignacao();
            mostraUnidade(); mostraQuantidadeUnidade();
            mostraNumUnidades(); mostraPreco();
            mostraTaxaIVA();
            mostraDataValidade(); mostraSeccao();
            mostraPrecisaFrio();
        } // Fim da função.

        /**
         * Converte um objecto da classe numa
         * cadeia de caracteres,
         * redefinindo/"overriding" a função
         * "toString()" herdada em cada classe Java.
         */

        public override String ToString()
        {
            return "[ codProduto = " + codProduto
              + ", designacao = " + designacao
              + ", quantidade por unidade = " + quantidadeUnidade
              + ", unidade = " + unidade
              + ", número de unidades = " + numUnidades
              + ", preço = " + preco
              + ", taxa de IVA = " + taxaIVA
              + ", data de validade = " + dataValidade
              + ", secção = " + seccao
              + ", precisa de frio? = " + precisaFrio + "]";
        } // Fim da função.

        // 2.7 Outras funções
        /*
         *      Faz uma pausa.
         */
        public void pausa()
        {
            Console.Write("\nPrima qq tecla para continuar ... ");
            Console.ReadLine();
        }// Fim da função "pausa()".

        public float precoComIVA(float preco, float taxaIVA)
        {
            return (preco * (1 + taxaIVA / 100));
        } // Fim da função.

    } // Fim da classe.
} // Fim do "namespace".