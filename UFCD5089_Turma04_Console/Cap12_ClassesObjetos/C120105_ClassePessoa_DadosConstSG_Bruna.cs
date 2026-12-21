//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Pessoa: dados + construtores + métodos setters e getters.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120105_ClassePessoa_DadosConstSG_Bruna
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
        public C120105_ClassePessoa_DadosConstSG_Bruna()
        {
            nome = ""; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.02 Construtor com um parâmetro.
        public C120105_ClassePessoa_DadosConstSG_Bruna(string n)
        {
            nome = n; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro.
        public C120105_ClassePessoa_DadosConstSG_Bruna(int id)
        {
            nome = ""; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C120105_ClassePessoa_DadosConstSG_Bruna(string n, int id)
        {
            nome = n; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C120105_ClassePessoa_DadosConstSG_Bruna(string n, int id, float a)
        {
            nome = n; altura = a; idade = id; genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C120105_ClassePessoa_DadosConstSG_Bruna(string n, int id, float a,
            char g)
        {
            nome = n; altura = a; idade = id; genero = g;

        }

        // 02.02 Funções ou métodos setters.
        //       Funções que permitem a atribuição de valores a cada
        //       dado do objeto.
        //       Podem também ser utilizadas para a validação de valores.

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public void setIdade(int idade)
        {
            this.idade = idade;
        }

        public void setAltura(float altura)
        {
            this.altura = altura;
        }

        public void setGenero(char g)
        {
            this.genero = g;
        }

        // 02.03 Funções ou métodos getters.
        //       Funções que permitem obter o valor de cada dado ou
        //       campo do objeto.
        //       Permitem verificar autorizações de acesso.

        public string getNome()
        {
            return nome;
        }

        public int getIdade()
        {
            return idade;
        }

        public float getAltura()
        {
            return altura;
        }

        public char getGenero()
        {
            return genero;
        }

    } // Fim da classe "C120105_ClassePessoa_DadosConstSG_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".