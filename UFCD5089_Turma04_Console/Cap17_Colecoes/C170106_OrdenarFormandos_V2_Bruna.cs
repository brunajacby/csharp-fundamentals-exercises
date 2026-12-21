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
    internal class C170106_OrdenarFormandos_V2_Bruna
    {
        //************************************************************
        // Função Principal do Programa
        //************************************************************
        public static void MainC170106(string[] args)
        {
            // 01. Dados

            List<C170105_Formando_Comparer_Bruna> formandos =
                new List<C170105_Formando_Comparer_Bruna>();

            formandos.Add(
                new C170105_Formando_Comparer_Bruna(100, "Maria Veiga", 18.5f));

            formandos.Add(
                new C170105_Formando_Comparer_Bruna(110, "Paulo Nunes", 18.7f));

            formandos.Add(
                new C170105_Formando_Comparer_Bruna(120, "Ana Barros", 19.5f));

            formandos.Add(
                new C170105_Formando_Comparer_Bruna(115, "Raul Fonseca", 17f));

            // 02. Algoritmo

            // Listagem antes da ordenação
            Console.WriteLine("Antes da ordenação:");

            foreach (C170105_Formando_Comparer_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

            formandos.Sort(new C170105_Formando_Comparer_Bruna.ComparadorNomeFormandoA());

            Console.WriteLine();
            Console.WriteLine("01. Ordenação por nome formando, ordem ascendente.");
            Console.WriteLine("Depois da ordenação:");

            foreach (C170105_Formando_Comparer_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

            // 02. Ordenação por formando, ordem ascendente.
            formandos.Sort(new C170105_Formando_Comparer_Bruna.ComparadorNumProcessoFormandoA());

            Console.WriteLine();
            Console.WriteLine("02. Ordenação por num processo formando, ordem ascendente.");
            Console.WriteLine("Depois da ordenação:");

            foreach (C170105_Formando_Comparer_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

            // 03. Ordenação por média total formando, ordem descendente.
            formandos.Sort(new C170105_Formando_Comparer_Bruna.ComparadorMediaTotalFormandoD());

            Console.WriteLine();
            Console.WriteLine("03. Ordenação por média total formando, ordem descendente.");
            Console.WriteLine("Depois da ordenação:");

            foreach (C170105_Formando_Comparer_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

        } // Fim da Função "Main()".

    } // Fim da classe "C170106_OrdenarFormandos_V2_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".