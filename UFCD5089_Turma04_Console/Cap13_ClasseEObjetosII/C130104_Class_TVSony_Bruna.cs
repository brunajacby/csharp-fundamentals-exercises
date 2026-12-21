using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap13_ClassesEObjetosII
{
    internal class C130104_Class_TVSony_Bruna : C130103_Interface_IComandoTV_Bruna
    {
        // 01. Dados
        int numCanal = 1;
        int nivelVolume = 5;

        // 02. Funções ou Métodos

        public void aumentaVolume()
        {
            nivelVolume++;
        }

        public void diminuiVolume()
        {
            nivelVolume--;
        }

        public void canalProximo()
        {
            numCanal++;
        }

        public void canalAnterior()
        {
            numCanal--;
        }

    } // Fim da classe "C130104_Class_TVSony_Bruna".
} // Fim do namespace "UFCD5089_Turma04_Console.Cap13_ClassesEObjetosII".