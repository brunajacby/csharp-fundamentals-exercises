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
    internal class C170104_OrdenarFormandos_V1_Bruna
    {
        //************************************************************
        // Função Principal do Programa
        //************************************************************
        public static void MainC170104(string[] args)
        {
            // 01. Dados

            List<C170103_Formando_IComparable_Bruna> formandos =
                new List<C170103_Formando_IComparable_Bruna>();

            formandos.Add(
                new C170103_Formando_IComparable_Bruna(100, "Maria Veiga", 18.5f));

            formandos.Add(
                new C170103_Formando_IComparable_Bruna(110, "Paulo Nunes", 18.7f));

            formandos.Add(
                new C170103_Formando_IComparable_Bruna(120, "Ana Barros", 19.5f));

            formandos.Add(
                new C170103_Formando_IComparable_Bruna(115, "Raul Fonseca", 17f));

            // 02. Algoritmo

            // Listagem antes da ordenação
            Console.WriteLine("Antes da ordenação:");

            foreach (C170103_Formando_IComparable_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

            formandos.Sort();
            // Aplica a função ou método de comparação "CompareTo"
            // definido na classe.

            // Listagem depois da ordenação
            Console.WriteLine();
            Console.WriteLine("Depois da ordenação:");

            foreach (C170103_Formando_IComparable_Bruna formando in formandos)
            {
                Console.WriteLine(formando.ToString2());
            }

        } // Fim da Função "Main()".

    } // Fim da classe "C170104_OrdenarFormandos_V1_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".