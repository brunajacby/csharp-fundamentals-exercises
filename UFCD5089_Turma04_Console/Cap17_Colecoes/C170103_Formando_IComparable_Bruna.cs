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
    internal class C170103_Formando_IComparable_Bruna :
        IComparable<C170103_Formando_IComparable_Bruna>
    {
        // 01. Dados - Propriedades

        public string NomeFormando { get; set; }
        public int NumProcessoFormando { get; set; }
        public float MediaTotalFormando { get; set; }

        // 02. Funções ou métodos

        // 02.01 Métodos construtores

        public C170103_Formando_IComparable_Bruna(int numProcesso,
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

        // 02.03 Função de comparação de dois objetos da classe

        public int CompareTo(C170103_Formando_IComparable_Bruna segundoObjeto)
        {
            // 01. Primeira hipótese:
            //     Ordenação dos objetos pela propriedade "NomeFormando".

            //     Ordenação ascendente
            // return this.NomeFormando.CompareTo(segundoObjeto.NomeFormando);

            //     Ordenação descendente
            // return segundoObjeto.NomeFormando.CompareTo(this.NomeFormando);


            // 02. Segunda hipótese:
            //     Ordenação dos objetos pela propriedade "NumProcessoFormando".

            //     Ordenação ascendente
            // return this.NumProcessoFormando.CompareTo(segundoObjeto.NumProcessoFormando);

            //     Ordenação descendente
            // return segundoObjeto.NumProcessoFormando.CompareTo(this.NumProcessoFormando);


            // 03. Terceira hipótese:
            //     Ordenação dos objetos pela propriedade "MediaTotalFormando".

            //     Ordenação ascendente
            // return this.MediaTotalFormando.CompareTo(segundoObjeto.MediaTotalFormando);

            //     Ordenação descendente
            return segundoObjeto.MediaTotalFormando.CompareTo(this.MediaTotalFormando);

        } // Fim da função "CompareTo()".

    } // Fim da classe "C170103_Formando_IComparable_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".