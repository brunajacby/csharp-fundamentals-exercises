//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Formando - dados + construtores.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120203_ClasseFormando_DadosConst_Bruna :
        C120111_ClassePessoa_DadosConstSGIIILE_Bruna
    {
        // 01. Dados
        public string nomeCurso;
        public int numTurma;
        public float mediaFinal;

        // 02. Funções ou métodos

        // 02.01 Métodos construtores.

        // 02.01.01 Construtor sem parâmetros
        public C120203_ClasseFormando_DadosConst_Bruna() : base()
        {
            // "base()" - função construtora da classe-mãe
            //            sem parâmetros
            // C120111_ClassePessoa_DadosConstSGIIILE_Bruna().

            nomeCurso = ""; numTurma = 0; mediaFinal = 0;
        }

        // 02.01.02 Construtor com um parâmetro
        public C120203_ClasseFormando_DadosConst_Bruna(string n) : base(n)
        {
            // "base(n)" - função construtora da classe-mãe
            //             com um parâmetro - string nome
            // C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n).

            nomeCurso = ""; numTurma = 0; mediaFinal = 0;
        }

        // 02.01.03 Construtor com três parâmetros
        public C120203_ClasseFormando_DadosConst_Bruna(string n, int id, float a)
            : base(n, id, a)
        {
            // "base(n,id,a)" - função construtora da classe-mãe
            //                  com três parâmetros.
            // C120111_ClassePessoa_DadosConstSGIIILE_Bruna(string n, int id, float a).

            nomeCurso = ""; numTurma = 0; mediaFinal = 0;
        }

    } // Fim da classe "C120203_ClasseFormando_DadosConst_Bruna".
} // Fim do namespace