//*****************************************************************************
// Capítulo 15 - Exceções
//*****************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap15_Excepcoes
{
    internal class C150105_ExcepcaoLimiteSuperior_Bruna : System.Exception
    {
        public string devolveMensagem()
        {
            return "Erro: ultrapassou o limite superior ou a capacidade do armazém.";
        }

        public void apresentaMensagem()
        {
            Console.WriteLine(devolveMensagem());
        }

        public void apresentaInfo()
        {
            this.apresentaMensagem();
            Console.WriteLine("Mensagem: " + this.Message);
            // "e.Messagem" - Mensagem de erro
            Console.WriteLine("Source: " + this.Source);
            // "e.Source" - Objeto fonte de erro
            Console.WriteLine("Stack trace" + this.StackTrace);
        }

    } //Fim da classe "C150105_ExcepcaoLimiteSuperior_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap15_Excepcoes".