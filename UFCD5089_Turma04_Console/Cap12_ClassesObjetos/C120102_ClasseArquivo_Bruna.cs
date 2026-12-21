//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Arquivo - instanciar a classe Pessoa, ou seja, criar um objeto.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120102_ClasseArquivo_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120102(string[] args)
        {
            //01.Dados
            // Declaração e inicialização de um objeto da classe
            // "C120101_ClassePessoa_Dados_Bruna".
            C120101_ClassePessoa_Dados_Bruna pessoa1 =
                new C120101_ClassePessoa_Dados_Bruna();

            pessoa1.nome = "Luísa Ferreira";

            Console.WriteLine("Nome: " + pessoa1.nome + ".");

        } // Fim da função "Main()".

    } // Fim da classe "C120102_ClasseArquivo_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".