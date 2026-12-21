using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap13_ClassesEObjetosII
{

    //*********************************************************
    //* Classe Pessoa
    //*********************************************************
    internal abstract class C130102_ClassePessoa_Abstract
    {
        // 01. Dados (campos ou atributos) + Propriedades
        //                                  02.02 "Setters"
        //                                  02.03 "Getters"

        public string Nome { get; set; }
        public int Idade { get; set; }
        public float Altura { get; set; }
        public char Genero { get; set; }

        // 02. Funções ou Métodos
        // 02.01 Funções ou Métodos Construtores
        //       São funções chamadas durante a
        //       inicialização de um objeto
        //       Têm o mesmo nome da classe

        // 02.01.01 Construtor sem parâmetros.
        public C130102_ClassePessoa_Abstract()
        {
            Nome = ""; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.02 Construtor com  um parâmetro I.
        public C130102_ClassePessoa_Abstract(string n)
        {
            Nome = n; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro II.
        public C130102_ClassePessoa_Abstract(int id)
        {
            Nome = ""; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C130102_ClassePessoa_Abstract(string n, int id)
        {
            Nome = n; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C130102_ClassePessoa_Abstract(string n, int id, float a)
        {
            Nome = n; Altura = a; Idade = id; Genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C130102_ClassePessoa_Abstract(string n, int id, float a, char g)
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
            this.Idade = Convert.ToInt32(Console.ReadLine());
        }

        public void leAltura()
        {
            Console.Write("Qual é a sua altura? ");
            this.Altura = (float)Convert.ToDouble(Console.ReadLine());
        }

        public void leGenero()
        {
            Console.Write("Qual é o seu género? ");
            this.Genero = Convert.ToChar(Console.ReadLine());
        }

        public void leTudoPessoa()
        {
            Console.WriteLine("Leitura de dados pessoais:");
            leNome();
            leIdade();
            leAltura();
            leGenero();
        }

        // 02.05 Métodos de escrita I.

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
            Console.WriteLine("Apresentação dos dados pessoais: ");
            mostraNome(); mostraIdade(); mostraAltura(); mostraGenero();
            Console.WriteLine();
        }

        // 02.06 Métodos de Escrita II
        //       Redefinição da fnção "ToString()"
        //       Sobreposição da versão anterior do método "ToString()".

        public override string ToString()
        {

            return "Dados Pessoais: "
                + Nome + ", "
                + Idade + " anos, "
                + Altura + " m, "
                + Genero + ".\n";

        } // Fim da função "ToString()".


        // 02.07 Outro Métodos

        public int obtemAnoNascimento(int anoAtual)
        {
            return (anoAtual - Idade);

        } // Fim da função "obtemAnoNascimento()".


    } // Fim da Classe "C130102_ClassePessoa_Abstract".

    //*********************************************************
    //* Classe Formando
    //*********************************************************
    internal class C130102_ClasseFormando : C130102_ClassePessoa_Abstract
    {
        // 01. Dados (Campos ou Atributos) + Propriedades
        //                                  02.02 "Setters"
        //                                  02.03 "Getters"

        public string NomeCurso { get; set; }
        public int NumTurma { get; set; }
        public float MediaFinal { get; set; }

        // Dado static:
        // acedido diretamente pela classe e não pelos objetos.
        // o acesso pelos objetos ao dado static faz-se por
        // métodos non static (neste caso, a propriedade)
        // é partilhado por todos os objetos da classe.
        internal static int numFormandos;

        // Propriedade definida com base no campo
        public int NumFormandos
        {
            set { numFormandos = value; }
            get { return numFormandos; }
        }

        // 02. Funções ou Métodos
        // 02.01 Funções ou Métodos Construtores

        // 02.01.01 Construtor sem parâmetros
        public C130102_ClasseFormando() : base()
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
            numFormandos++;
        }

        // 02.01.02 Construtor com um parâmetro
        public C130102_ClasseFormando(string n) : base(n)
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
            numFormandos++;
        }

        // 02.01.03 Construtor com três parâmetros
        public C130102_ClasseFormando(string n, int id, float a)
            : base(n, id, a)
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
            numFormandos++;
        }

        // 02.04 Métodos de leitura.

        public void leNomeCurso()
        {
            Console.Write("Qual é o nome do curso a frequentar? ");
            this.NomeCurso = Console.ReadLine();
        }

        public void leNumTurma()
        {
            Console.Write("Qual é o número da turma? ");
            this.NumTurma = Convert.ToInt32(Console.ReadLine());
        }

        public void leMediaFinal()
        {
            Console.Write("Qual é a sua média final? ");
            this.MediaFinal = (float)Convert.ToDouble(Console.ReadLine());
        }

        public void leTudoFormando()
        {
            Console.WriteLine();
            Console.WriteLine("Leitura dos dados do formando:");
            leTudoPessoa();
            Console.WriteLine();
            Console.WriteLine("Leitura de dados do curso e da turma:");
            leNomeCurso();
            leNumTurma();
            leMediaFinal();
            Console.WriteLine();
        }

        // 02.05 Métodos de escrita.

        public void mostraNomeCurso()
        {
            Console.WriteLine("Nome do curso: " + this.NomeCurso + ".");
        }

        public void mostraNumTurma()
        {
            Console.WriteLine("Número da turma: " + this.NumTurma + ".");
        }

        public void mostraMediaFinal()
        {
            Console.WriteLine("Média final: "
                + String.Format("{0:0.00}", this.MediaFinal)
                + " valores.");
        }

        public void mostraTudoFormando()
        {
            Console.WriteLine("Dados do Formando: ");
            mostraTudoPessoa();
            Console.WriteLine("Dados do Curso e da Turma:");
            mostraNomeCurso(); mostraNumTurma(); mostraMediaFinal();
            Console.WriteLine();
        }

        // 02.06 Métodos de Escrita II
        //       Redefinição da fnção "ToString()"
        //       Sobreposição da versão anterior do método "ToString()".

        public override string ToString()
        {

            return "Formando: "
                + Nome + ", "
                + Idade + " anos, "
                + Altura + " m, "
                + Genero + ".\n"
                + "Curso: " + NomeCurso + NumTurma + ", "
                + "Média final: " + MediaFinal + " valores.\n";

        } // Fim da função "ToString()".

        // 02.07 Função static
        //       Acedida apenas pela classe e não pelos objetos.

        public static int getNumFormandos()
        {
            return numFormandos;

        } // Fim da função "getNumFormandos()".

    } // Fim da classe "C130102_ClasseFormando".


    //*********************************************************
    //* Classe Principal
    //*********************************************************
    internal class C130102_CentroDeFormacaoV_Static_Bruna
    {

        //***********************************************
        //* Função Principal do Programa
        //***********************************************
        public static void MainC130102(string[] args)
        {

            Console.WriteLine("Criação do primeiro objeto:");

            C130102_ClasseFormando formando1 =
                new C130102_ClasseFormando("Ana Moreira");

            //formando1.leTudoFormando();
            //formando1.mostraTudoFormando();

            //Console.WriteLine(formando1.ToString());

            Console.WriteLine("Número de formandos através da classe: "
                + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através do primeiro objeto: "
                + formando1.NumFormandos + ".");

            Console.WriteLine("\nCriação do segundo objeto:");

            C130102_ClasseFormando formando2 =
                new C130102_ClasseFormando("Joana Batista");

            Console.WriteLine("Número de formandos através da classe: "
                + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através do primeiro objeto: "
                + formando1.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do segundo objeto: "
                + formando2.NumFormandos + ".");

            Console.WriteLine("\nCriação do terceiro objeto:");

            C130102_ClasseFormando formando3 =
                new C130102_ClasseFormando("Cláudia Varandas");

            Console.WriteLine("Número de formandos através da classe: "
                + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através do primeiro objeto: "
                + formando1.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do segundo objeto: "
                + formando2.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do terceiro objeto: "
                + formando3.NumFormandos + ".");

            Console.WriteLine("\nForçar a alteração do dado estático através da classe:");

            C130102_ClasseFormando.numFormandos = 10;

            Console.WriteLine("Número de formandos através da classe: "
                + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através do primeiro objeto: "
                + formando1.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do segundo objeto: "
                + formando2.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do terceiro objeto: "
                + formando3.NumFormandos + ".");

            Console.WriteLine("\nForçar a alteração do dado estático "
                + "através do 'formando1': ");
            formando1.NumFormandos = 100;
            Console.WriteLine("Número de formandos através da Classe: "
            + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através do primeiro objeto: "
            + formando1.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do segundo objeto: "
            + formando2.NumFormandos + ".");
            Console.WriteLine("Número de formandos através do terceiro objeto: "
            + formando3.NumFormandos + ".");


            Console.WriteLine("Número de formandos através da Classe - dado: "
             + C130102_ClasseFormando.numFormandos + ".");
            Console.WriteLine("Número de formandos através da Classe - método: "
             + C130102_ClasseFormando.getNumFormandos() + ".");

        } // Fim da função "Main().

    }  // Fim da classe "C130102_CentroDeFormacaoV_Static_Bruna".
} // Fim do "namespace" "UFCD5089_Turma04_Console.Cap13_ClassesEObjetosII".