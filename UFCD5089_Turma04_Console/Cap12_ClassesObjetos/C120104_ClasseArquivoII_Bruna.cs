//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Arquivo 2 - exemplificar os construtores criados.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120204_ClasseArquivoII_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120104(string[] args)
        {

            // Declaração e inicialização de um objeto
            // utilizando o construtor sem argumentos:

            C120103_ClassePessoa_DadosConst_Bruna pessoa1 =
                new C120103_ClassePessoa_DadosConst_Bruna();

            // Declaração e inicialização de um objeto
            // utilizando o construtor com um argumento.

            C120103_ClassePessoa_DadosConst_Bruna pessoa2 =
                new C120103_ClassePessoa_DadosConst_Bruna("Maria Rodrigues");

            Console.WriteLine("Nome da segunda pessoa: "
                + pessoa2.nome + ".");

            Console.WriteLine();

            // Declaração e inicialização de um objeto
            // utilizando o construtor com todos os argumentos.

            C120103_ClassePessoa_DadosConst_Bruna pessoa3 =
                new C120103_ClassePessoa_DadosConst_Bruna(
                "Ana Moreira",
                33,
                1.77f,
                'F');

            Console.WriteLine("Dados da terceira pessoa: ");
            Console.WriteLine("Nome: " + pessoa3.nome + ".");
            Console.WriteLine("Idade: " + pessoa3.idade + " anos.");
            Console.WriteLine("Altura: " + pessoa3.altura + " m.");
            Console.WriteLine("Género: " + pessoa3.genero.ToString() + ".");

        } // Fim da função "Main()".

    } // Fim da classe "C120204_ClasseArquivoII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".