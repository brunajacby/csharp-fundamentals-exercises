//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Centro de Formação 2.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120204_CentroDeFormacaoII_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120204(string[] args)
        {

            C120203_ClasseFormando_DadosConst_Bruna formando1 =
                new C120203_ClasseFormando_DadosConst_Bruna("Noémia Moreira");

            Console.WriteLine("Dados do primeiro formando: ");
            Console.WriteLine("Nome: " + formando1.Nome + ".");
            Console.WriteLine();

            C120203_ClasseFormando_DadosConst_Bruna formando2 =
                new C120203_ClasseFormando_DadosConst_Bruna(
                "Anabela Morais", 25, 1.77f);

            Console.WriteLine("Dados do segundo formando: ");
            Console.WriteLine("Nome: " + formando2.Nome + ".");
            Console.WriteLine("Idade: " + formando2.Idade + " anos.");
            Console.WriteLine("Altura: " + formando2.Altura + " m.");

        } // Fim da função "Main()".

    } // Fim da classe "C120204_CentroDeFormacaoII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".