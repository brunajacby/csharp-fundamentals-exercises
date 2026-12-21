//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Pessoa: dados + construtores + setters e getters 3
//* (propriedades na forma mais simplificada).
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120109_ClassePessoa_DadosConstSGIII_Bruna
    {
        // 01. Dados + propriedades
        public string Nome { get; set; }
        public int Idade { get; set; }
        public float Altura { get; set; }
        public char Genero { get; set; }

        // 02. Funções ou métodos
        // 02.01 Métodos ou funções construtoras.
        //       São funções chamadas durante a inicialização do objeto.
        //       Têm o mesmo nome da classe.

        // 02.01.01 Construtor sem parâmetros.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna()
        {
            Nome = ""; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.02 Construtor com um parâmetro.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna(string n)
        {
            Nome = n; Altura = 0.0f; Idade = 0; Genero = '\0';

        }

        // 02.01.03 Construtor com um parâmetro.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna(int id)
        {
            Nome = ""; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.04 Construtor com dois parâmetros.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna(string n, int id)
        {
            Nome = n; Altura = 0.0f; Idade = id; Genero = '\0';

        }

        // 02.01.05 Construtor com três parâmetros.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna(string n, int id, float a)
        {
            Nome = n; Altura = a; Idade = id; Genero = '\0';

        }

        // 02.01.06 Construtor com todos os parâmetros.
        public C120109_ClassePessoa_DadosConstSGIII_Bruna(string n, int id, float a,
            char g)
        {
            Nome = n; Altura = a; Idade = id; Genero = g;

        }

    } // Fim da classe "C120109_ClassePessoa_DadosConstSGIII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".