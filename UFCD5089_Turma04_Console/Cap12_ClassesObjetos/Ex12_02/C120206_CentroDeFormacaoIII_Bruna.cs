//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Centro de Formação III.
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120206_CentroDeFormacaoIII_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120206(string[] args)
        {
            C120205_ClasseFormando_DadosConstSGLE_Bruna formando1 =
                new C120205_ClasseFormando_DadosConstSGLE_Bruna();

            formando1.leTudoFormando();
            formando1.mostraTudoFormando();

        } // Fim da função "Main()".

    } // Fim da classe "C120206_CentroDeFormacaoIII_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".