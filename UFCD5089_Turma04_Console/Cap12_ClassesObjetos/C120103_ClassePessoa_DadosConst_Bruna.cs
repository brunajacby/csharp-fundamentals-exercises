//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Pessoa: dados + funções construtoras.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120103_ClassePessoa_DadosConst_Bruna
    {
        // 01. Dados
        internal string nome;
        public int idade;
        public float altura;
        public char genero;

        // 02. Funções ou métodos

        // 02.01 Métodos ou funções construtoras.
        //       São funções chamadas durante a inicialização do objeto.
        //       Têm o mesmo nome da classe.

        // 02.01.01 Construtor sem parâmetros.
        public C120103_ClassePessoa_DadosConst_Bruna()
        {
            nome = ""; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.02 Construtor com um parâmetro.
        public C120103_ClassePessoa_DadosConst_Bruna(string n)
        {
            nome = n; altura = 0.0f; idade = 0; genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro.
        public C120103_ClassePessoa_DadosConst_Bruna(int id)
        {
            nome = ""; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C120103_ClassePessoa_DadosConst_Bruna(string n, int id)
        {
            nome = n; altura = 0.0f; idade = id; genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C120103_ClassePessoa_DadosConst_Bruna(string n, int id, float a)
        {
            nome = n; altura = a; idade = id; genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C120103_ClassePessoa_DadosConst_Bruna(string n, int id, float a,
            char g)
        {
            nome = n; altura = a; idade = id; genero = g;

        }

    } // Fim da classe "C120103_ClassePessoa_DadosConst_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".