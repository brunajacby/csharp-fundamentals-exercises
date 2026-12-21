//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Pessoa: dados + construtores + setters e getters
//* + métodos de leitura e escrita.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120111_ClassePessoa_DadosConstSGIIILE_Bruna
    {
        // 01. Dados
        public string Nome { get; set; }
        public int Idade { get; set; }
        public float Altura { get; set; }
        public char Genero { get; set; }

        // 02. Funções ou métodos

        // 02.01 Métodos construtores.

        // 02.01.01 Construtor sem parâmetros.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna()
        {
            Nome = ""; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.02 Construtor com um parâmetro.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n)
        {
            Nome = n; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna(int id)
        {
            Nome = ""; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n, int id)
        {
            Nome = n; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n, int id,
            float a)
        {
            Nome = n; Altura = a; Idade = id; Genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n, int id,
            float a, char g)
        {
            Nome = n; Altura = a; Idade = id; Genero = g;

        }

        // 02.04 Métodos de leitura.

        public void leNome()
        {
            Console.Write("Qual é o seu nome? ");
            this.Nome = Console.ReadLine();
        }

        public void leIdade()
        {
            Console.Write("Qual é a sua idade? ");
            this.Idade =
                Convert.ToInt32(Console.ReadLine());
        }

        public void leAltura()
        {
            Console.Write("Qual é a sua altura? ");
            this.Altura =
                (float)Convert.ToDouble(Console.ReadLine());
        }

        public void leGenero()
        {
            Console.Write("Qual é o seu género? ");
            this.Genero =
                Convert.ToChar(Console.ReadLine());
        }

        public void leTudoPessoa()
        {
            Console.WriteLine("Leitura de dados pessoais:");
            leNome();
            leIdade();
            leAltura();
            leGenero();
        }

        // 02.05 Métodos de escrita.

        public void mostraNome()
        {
            Console.WriteLine("Nome: " + this.Nome + ".");
        }

        public void mostraIdade()
        {
            Console.WriteLine("Idade: " + this.Idade + " anos.");
        }

        public void mostraAltura()
        {
            Console.WriteLine("Altura: "
                + String.Format("{0:0.00}", this.Altura)
                + " m.");
        }

        public void mostraGenero()
        {
            Console.WriteLine("Género: " + this.Genero + ".");
        }

        public void mostraTudoPessoa()
        {
            Console.WriteLine();
            Console.WriteLine("Apresentação dos dados pessoais:");
            mostraNome();
            mostraIdade();
            mostraAltura();
            mostraGenero();
        }

        //02.06 Métodos de Escrita II
        // Redefinição da função ToString().
        public override string ToString()
        {
            return "Dados pessoais: " + Nome + ", "
                + Idade + " anos, "
                + Altura + " m, "
                + Genero + ".\n";

        }
        //Fim da função "ToString()".


        //02.07 Outros Métodos.
        public int obtemAnoNascimento(int anoAtual)
        {
            return anoAtual - Idade;

        } // Fim da função "obtemAnoNascimento()".

    } // Fim da classe "C120111_ClassePessoa_DadosConstSGIIILE_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".