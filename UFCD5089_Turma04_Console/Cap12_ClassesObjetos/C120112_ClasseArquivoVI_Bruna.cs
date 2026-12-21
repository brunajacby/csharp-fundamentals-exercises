//***************************************************************************
//* Capítulo 12 - Classes e Objetos
//***************************************************************************
//* Classe Arquivo 6
//***************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap12_ClassesObjetos
{
    internal class C120112_ClasseArquivoVI_Bruna
    {
        //***********************************************************************
        //* Função Principal
        //***********************************************************************
        public static void MainC120112(string[] args)
        {
            // 01. Dados
            // Declaração e inicialização do objeto pessoa1.
            C120111_ClassePessoa_DadosConstSGIIILE_Bruna pessoa1 =
                new C120111_ClassePessoa_DadosConstSGIIILE_Bruna();

            // 02. Algoritmo
            pessoa1.leTudoPessoa();
            pessoa1.mostraTudoPessoa();

            Console.WriteLine(pessoa1.ToString());

        } // Fim da função "Main()".

    } // Fim da classe "C120112_ClasseArquivoVI_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap12_ClassesObjetos".