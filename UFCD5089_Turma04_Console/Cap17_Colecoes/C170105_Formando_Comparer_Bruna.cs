//************************************************************
//* Capítulo 17 - Coleções
//************************************************************
//*
//* Estruturas Homogéneas Dinâmicas
//*
//*     Homogéneas - Os elementos destas estruturas são todos do mesmo
//*                   tipo.
//*
//*     Dinâmicas - O número de elementos da estrutura não é fixo.
//*
//* Coleções em Java/C# - Vetores Homogéneos:
//*
//*     Java - ArrayList
//*     C# - List
//*
//* Outras Coleções:
//*     Pilha  -> Stack -> Last In First Out - LIFO
//*     Fila   -> Queue -> First In First Out - FIFO
//*
//************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap17_Colecoes
{
    internal class C170105_Formando_Comparer_Bruna
    {
        // 01. Dados - Propriedades

        public string NomeFormando { get; set; }
        public int NumProcessoFormando { get; set; }
        public float MediaTotalFormando { get; set; }

        // 02. Funções ou métodos

        // 02.01 Métodos construtores

        public C170105_Formando_Comparer_Bruna(int numProcesso,
            string nomeFormando, float mediaTotalFormando)
        {
            NumProcessoFormando = numProcesso;
            NomeFormando = nomeFormando;
            MediaTotalFormando = mediaTotalFormando;

        } // Fim do construtor.

        // 02.02 Funções de apresentação de valores

        public override string ToString()
        {
            return "Número de formando: " + NumProcessoFormando
                + ", Nome do formando: " + NomeFormando
                + ", Média: " + MediaTotalFormando + ".";
        }

        public string ToString2()
        {
            return "(" + NumProcessoFormando
                + ", " + NomeFormando
                + ", " + MediaTotalFormando + ")";
        }

        // 02.03 Comparadores

        // 02.03.01 Comparadores da propriedade "NomeFormando"
        public class ComparadorNomeFormandoA :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                string nomeFormando1 = primeiroObjeto.NomeFormando;
                string nomeFormando2 = segundoObjeto.NomeFormando;

                // Ordem ascendente
                return nomeFormando1.CompareTo(nomeFormando2);

                // Ordem descendente
                // return nomeFormando2.CompareTo(nomeFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorNomeFormandoA".

        // Comparador de ordem descendente
        public class ComparadorNomeFormandoD :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                string nomeFormando1 = primeiroObjeto.NomeFormando;
                string nomeFormando2 = segundoObjeto.NomeFormando;

                // Ordem ascendente
                // return nomeFormando1.CompareTo(nomeFormando2);

                // Ordem descendente
                return nomeFormando2.CompareTo(nomeFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorNomeFormandoD".


        // 02.03.02 Comparadores da propriedade "NumProcessoFormando"
        public class ComparadorNumProcessoFormandoA :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                int numProcessoFormando1 = primeiroObjeto.NumProcessoFormando;
                int numProcessoFormando2 = segundoObjeto.NumProcessoFormando;

                // Ordem ascendente
                return numProcessoFormando1.CompareTo(numProcessoFormando2);

                // Ordem descendente
                // return numProcessoFormando2.CompareTo(numProcessoFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorNumProcessoFormandoA".

        // Comparador de ordem descendente
        public class ComparadorNumProcessoFormandoD :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                int numProcessoFormando1 = primeiroObjeto.NumProcessoFormando;
                int numProcessoFormando2 = segundoObjeto.NumProcessoFormando;

                // Ordem ascendente
                // return numProcessoFormando1.CompareTo(numProcessoFormando2);

                // Ordem descendente
                return numProcessoFormando2.CompareTo(numProcessoFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorNumProcessoFormandoD".

        // 02.03.03 Comparadores da propriedade "MediaTotalFormando"
        public class ComparadorMediaTotalFormandoA :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                float mediaTotalFormando1 = primeiroObjeto.MediaTotalFormando;
                float mediaTotalFormando2 = segundoObjeto.MediaTotalFormando;

                // Ordem ascendente
                return mediaTotalFormando1.CompareTo(mediaTotalFormando2);

                // Ordem descendente
                // return mediaTotalFormando2.CompareTo(mediaTotalFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorMediaTotalFormandoA".

        // Comparador de ordem descendente
        public class ComparadorMediaTotalFormandoD :
            Comparer<C170105_Formando_Comparer_Bruna>
        {
            public override int Compare(C170105_Formando_Comparer_Bruna primeiroObjeto,
                C170105_Formando_Comparer_Bruna segundoObjeto)
            {
                float mediaTotalFormando1 = primeiroObjeto.MediaTotalFormando;
                float mediaTotalFormando2 = segundoObjeto.MediaTotalFormando;

                // Ordem ascendente
                // return mediaTotalFormando1.CompareTo(mediaTotalFormando2);

                // Ordem descendente
                return mediaTotalFormando2.CompareTo(mediaTotalFormando1);

            } // Fim da função "Compare()".

        } // Fim da classe "ComparadorMediaTotalFormandoD".

    } // Fim da classe "C170105_Formando_Comparer_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".