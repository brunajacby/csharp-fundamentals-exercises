//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Pessoa: dados + construtores + setters e getters 2
//* (propriedades - versão mais recente do C#).
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120107_ClassePessoa_DadosConstSGII_Bruna
    {
        // 01. Dados (privados - princípio da abstração de dados)
        private string nome;
        private int idade;
        private float altura;
        private char genero;

        // 02. Funções ou métodos

        // 02.01 Métodos ou funções construtoras.
        //       São funções chamadas durante a inicialização do objeto.
        //       Têm o mesmo nome da classe.

        // 02.01.01 Construtor sem parâmetros.
        public C120107_ClassePessoa_DadosConstSGII_Bruna()
        {
            nome = ""; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.02 Construtor com um parâmetro.
        public C120107_ClassePessoa_DadosConstSGII_Bruna(string n)
        {
            nome = n; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro.
        public C120107_ClassePessoa_DadosConstSGII_Bruna(int id)
        {
            nome = ""; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C120107_ClassePessoa_DadosConstSGII_Bruna(string n, int id)
        {
            nome = n; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C120107_ClassePessoa_DadosConstSGII_Bruna(string n, int id, float a)
        {
            nome = n; altura = a; idade = id; genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C120107_ClassePessoa_DadosConstSGII_Bruna(string n, int id, float a,
            char g)
        {
            nome = n; altura = a; idade = id; genero = g;

        }


        // 02.02 Funções ou Métodos "Setters"
        //       Funções que permitem a atribuição de valores
        //       a cada dado do objeto. Podem também ser utilizados
        //       para a validação de valores.

        // 02.03 Funções ou Métodos "Getters"
        //       Funções que permitem obter o valor de cada
        //       dado ou campo do objeto.
        //       Permite verificar autorizações de acesso.

        // Numa versão mais recente do C#, definem-se propriedades.

        // Definição da propriedade Nome.
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        // Definição da propriedade Idade.
        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }

        // Definição da propriedade Altura.
        public float Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        // Definição da propriedade Genero.
        public char Genero
        {
            get { return genero; }
            set { genero = value; }
        }

    } // Fim da classe "C120107_ClassePessoa_DadosConstSGII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".