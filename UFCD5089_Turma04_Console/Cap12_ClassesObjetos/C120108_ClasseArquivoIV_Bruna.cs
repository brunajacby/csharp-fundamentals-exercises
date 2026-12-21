//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Arquivo 4 - utilizar os setters e os getters
//* através das propriedades.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120108_ClasseArquivoIV_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120108(string[] args)
        {
            // 01. Dados
            // Declaração e inicialização do objeto pessoa1.
            C120107_ClassePessoa_DadosConstSGII_Bruna pessoa1 =
                new C120107_ClassePessoa_DadosConstSGII_Bruna();

            // 02. Algoritmo
            // 02.01 Obter as entradas (a propriedade funciona como setter).
            Console.Write("Qual é o seu nome? ");
            pessoa1.Nome = Console.ReadLine();

            Console.Write("Qual é a sua idade? ");
            pessoa1.Idade = Convert.ToInt32(Console.ReadLine());

            Console.Write("Qual é a sua altura? ");
            pessoa1.Altura = (float)Convert.ToDouble(Console.ReadLine());

            Console.Write("Qual é o género? ");
            pessoa1.Genero = Convert.ToChar(Console.ReadLine());

            // 02.02 Apresentação da saída (a propriedade funciona como getter).
            Console.WriteLine();
            Console.WriteLine("Dados do objeto pessoa1:");
            Console.WriteLine("Nome: " + pessoa1.Nome + ".");
            Console.WriteLine("Idade: " + pessoa1.Idade + " anos.");
            Console.WriteLine("Altura: " + pessoa1.Altura + " m.");
            Console.WriteLine("Género: " + pessoa1.Genero + ".");

        } // Fim da função "Main()".

    } // Fim da classe "C120108_ClasseArquivoIV_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".