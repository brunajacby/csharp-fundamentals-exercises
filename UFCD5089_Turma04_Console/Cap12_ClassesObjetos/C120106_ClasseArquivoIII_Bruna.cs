//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Arquivo 3 - utilizar os setters e os getters.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120106_ClasseArquivoIII_Bruna
    {
        //***********************************************************************
        //* Função Principal.
        //***********************************************************************
        public static void MainC120106(string[] args)
        {
            // 01. Dados
            // Declaração e inicialização do objeto pessoa1.
            C120105_ClassePessoa_DadosConstSG_Bruna pessoa1 =
                new C120105_ClassePessoa_DadosConstSG_Bruna();

            // 02. Algoritmo
            // 02.01 Obter as entradas.
            Console.Write("Qual é o seu nome? ");
            pessoa1.setNome(Console.ReadLine());

            Console.Write("Qual é a sua idade? ");
            pessoa1.setIdade(
                Convert.ToInt32(Console.ReadLine()));

            Console.Write("Qual é a sua altura? ");
            pessoa1.setAltura(
                (float)Convert.ToDouble(Console.ReadLine()));

            Console.Write("Qual é o género? ");
            pessoa1.setGenero(
                Convert.ToChar(Console.ReadLine()));

            // 02.02 Apresentação da saída.
            Console.WriteLine();
            Console.WriteLine("Dados do objeto pessoa1:");
            Console.WriteLine("Nome: " + pessoa1.getNome() + ".");
            Console.WriteLine("Idade: " + pessoa1.getIdade() + " anos.");
            Console.WriteLine("Altura: " + pessoa1.getAltura() + " metros.");
            Console.WriteLine("Género: " + pessoa1.getGenero() + ".");

        } // Fim da função "Main()".

    } // Fim da classe "C120106_ClasseArquivoIII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".