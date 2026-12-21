//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Formando - dados + construtores + setters e getters
//* + métodos de leitura e escrita.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120205_ClasseFormando_DadosConstSGLE_Bruna :
        C120111_ClassePessoa_DadosConstSGIIILE_Bruna
    {
        // 01. Dados + propriedades
        public string NomeCurso { get; set; }
        public int NumTurma { get; set; }
        public float MediaFinal { get; set; }

        // 02. Funções ou métodos

        // 02.01 Métodos construtores.

        // 02.01.01 Construtor sem parâmetros
        public C120205_ClasseFormando_DadosConstSGLE_Bruna() : base()
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
        }

        // 02.01.02 Construtor com um parâmetro
        public C120205_ClasseFormando_DadosConstSGLE_Bruna(string n) : base(n)
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
        }

        // 02.01.03 Construtor com três parâmetros
        public C120205_ClasseFormando_DadosConstSGLE_Bruna(string n, int id,
            float a) : base(n, id, a)
        {
            NomeCurso = ""; NumTurma = 0; MediaFinal = 0;
        }

        // 02.02 Setters e 02.03 Getters: nas propriedades.

        // 02.04 Métodos de leitura.

        public void leNomeCurso()
        {
            Console.Write("Qual é o nome do curso a frequentar? ");
            this.NomeCurso = Console.ReadLine();
        }

        public void leNumTurma()
        {
            Console.Write("Qual é o número da turma? ");
            this.NumTurma =
                Convert.ToInt32(Console.ReadLine());
        }

        public void leMediaFinal()
        {
            Console.Write("Qual é a sua média final? ");
            this.MediaFinal =
                (float)Convert.ToDouble(Console.ReadLine());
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
            Console.WriteLine();
            Console.WriteLine("Dados do formando:");
            mostraTudoPessoa();
            Console.WriteLine();
            Console.WriteLine("Dados do curso e da turma:");
            mostraNomeCurso();
            mostraNumTurma();
            mostraMediaFinal();
        }

    } // Fim da classe "C120205_ClasseFormando_DadosConstSGLE_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".