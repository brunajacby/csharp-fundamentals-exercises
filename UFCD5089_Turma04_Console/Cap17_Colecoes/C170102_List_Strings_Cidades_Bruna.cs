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
    internal class C170102_List_Strings_Cidades_Bruna
    {
        //************************************************************
        // Função Principal do Programa
        //************************************************************
        public static void MainC170102(string[] args)
        {
            ///////////////////////////////////////////////////////////////////////////////
            // 01. Declaração de um vetor dinâmico de cadeias de caracteres (strings).
            ///////////////////////////////////////////////////////////////////////////////
            // Vetor dinâmico de objetos.

            List<string> cidades = new List<string>();

            ////////////////////////////////////////////////////////////////////
            // 02. Obter o número de elementos do vetor dinâmico tipo List
            ///////////////////////////////////////////////////////////////////

            Console.WriteLine("\n-> 02 Número de elementos: "
                + cidades.Count + ".");
            Console.WriteLine(); // Número de elementos: 0.

            //////////////////////////////////////////////////////////////
            // 03. Adição de elementos
            /////////////////////////////////////////////////////////////

            Console.WriteLine("\n-> 03. Adição de novos elementos.");

            // 03.01. Adição de elementos no fim do vetor
            Console.WriteLine("   03.01 Adição de 3 elementos no fim do vetor:");
            cidades.Add("Lisboa");
            cidades.Add("Coimbra");
            cidades.Add("Porto");
            Console.WriteLine("   Número de elementos: "
                + cidades.Count + ".");

            // 03.02. Adição de elementos numa determinada posição
            Console.WriteLine("   03.02 Adição de elemento na 3.ª posição:");
            cidades.Insert(2, "Aveiro");
            Console.WriteLine("   Número de elementos: "
                + cidades.Count + ".");

            //Índices   0      1       2      3
            // -> Listagem de elementos: Lisboa Coimbra Aveiro Porto

            // 03.03. Adição de elemento com substituição
            Console.WriteLine("   03.03 Substituição na 2.ª posição:");
            cidades[1] = "Guarda";
            Console.WriteLine("   Número de elementos: "
                + cidades.Count + ".");

            //Índices   0      1      2      3
            // -> Listagem de elementos: Lisboa Guarda Aveiro Porto

            /////////////////////////////////////////////////////////////
            // 04. Listagem de elementos
            ////////////////////////////////////////////////////////////
            Console.WriteLine("\n-> 04. Listagem de elementos.");

            // 04.01. Listagem de elementos através do ciclo de contagem - contador
            Console.Write("   04.01 Listagem de elementos - 'for' - contador:");

            for (int cCidade = 0; cCidade < cidades.Count; cCidade++)
            {
                Console.Write(" " + cidades[cCidade]);
            }

            Console.WriteLine(".");
            //Índices   0      1      2
            // 04.01 Listagem de elementos através - for - contador: Lisboa Coimbra Porto

            // 04.02 Listagem de elementos através do ciclo para coleções "foreach".
            Console.Write("   04.02 Listagem de elementos - 'foreach':");

            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }

            Console.WriteLine(".");

            // 04.03. Listagem de elementos através da função "ToString", após
            //        definição -> identificador do vetor 

            Console.Write("   04.03 Identificador do 'vetor': ");
            Console.WriteLine(cidades.ToString());
            Console.WriteLine();

            /////////////////////////////////////////////////////////////
            // 05. Pesquisa de elementos num vetor dinâmico
            ////////////////////////////////////////////////////////////
            Console.WriteLine("\n-> 05. Pesquisa de elementos.");

            // 05.01. Obter um elemento a partir do seu índice
            Console.WriteLine("   05.01 Acesso a elemento a partir do seu índice:");
            Console.WriteLine("   Primeiro elemento da lista: "
                + cidades[0].ToString() + ".");

            // Resposta: Lisboa

            // 05.02. Obter o índice ou posição de um elemento (primeira ocorrência)
            Console.Write("   05.02 Obter o índice ou posição do elemento 'Porto':");
            Console.WriteLine(" " + cidades.IndexOf("Porto") + ".");

            // Resposta: 3

            // 05.03. Obter o índice da última ocorrência de um elemento
            cidades.Insert(0, "Faro");
            cidades.Add("Lisboa");

            //Índices   0    1      2      3      4     5
            // -> Listagem de elementos: Faro Lisboa Guarda Aveiro Porto Lisboa

            Console.Write("   Listagem de elementos - 'foreach':");

            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }

            Console.WriteLine(".");

            Console.Write("   05.03 Obter o índice da última ocorrência de 'Lisboa':");
            Console.WriteLine(" " + cidades.LastIndexOf("Lisboa") + ".");

            // Resposta: 5

            /////////////////////////////////////////////////////////////
            // 06. Remoção de elementos de um vetor dinâmico
            ////////////////////////////////////////////////////////////
            Console.WriteLine("\n-> 06. Remoção de elementos.");

            // 06.01 Remoção do elemento com o índice especificado.
            Console.WriteLine("   06.01 Remoção do elemento com o índice 2.");
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 6
            cidades.RemoveAt(2);
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            //            Índices:  0    1      2      3     4
            //   -> Listagem de elementos:  Faro Lisboa Aveiro Porto Lisboa
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 5

            // 06.02 Remoção da primeira ocorrência de um elemento.
            Console.WriteLine("   06.02 Remoção da primeira ocorrência do elemento 'Aveiro'.");
            cidades.Remove("Aveiro");
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            //            Índices:  0    1      2     3
            //   -> Listagem de elementos:  Faro Lisboa Porto Lisboa
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 4

            // 06.03 Remoção de todas as ocorrências de um elemento.
            Console.WriteLine("   06.03 Remoção de todas as ocorrências de 'Lisboa'.");
            cidades.RemoveAll(p => p == "Lisboa");
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            //            Índices:  0    1
            //   -> Listagem de elementos:  Faro Porto
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 2

            // 06.04 Remoção de todos os elementos da lista
            Console.WriteLine("   06.04 Remoção de todos os elementos do vetor dinâmico.");
            cidades.RemoveRange(0, cidades.Count);
            //                  - índice inicial onde vai começar a remover.
            //                    - Número de elementos a remover
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 0

            /////////////////////////////////////////////////////////////
            // 07. Ordenação de elementos de um vetor dinâmico
            ////////////////////////////////////////////////////////////
            Console.WriteLine("\n-> 07. Ordenação de elementos.");

            cidades.Add("Faro");
            cidades.Add("Setubal");
            cidades.Add("Lisboa");
            cidades.Add("Coimbra");
            cidades.Add("Aveiro");
            cidades.Add("Porto");
            cidades.Add("braga");
            cidades.Add("lisboa");

            Console.WriteLine("   Antes da ordenação:");
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 8

            // 07.01 Ordenação ascendente dos elementos do vetor.
            cidades.Sort();

            Console.WriteLine("   Depois da ordenação ascendente:");
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            //            ->Índices:          0      1     2      3    4      5      6     7
            //            -> Listagem:     Aveiro braga Coimbra Faro lisboa Lisboa Porto Setubal
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 8

            // 07.02 Ordenação descendente dos elementos do vetor.
            cidades.Reverse();

            Console.WriteLine("   Depois da ordenação descendente:");
            Console.Write("   Listagem de elementos - 'foreach':");
            foreach (string cidade in cidades)
            {
                Console.Write(" " + cidade);
            }
            Console.WriteLine(".");
            //         -> Índices:     0       1     2      3      4    5       6     7
            //         -> Listagem: Setubal Porto Lisboa lisboa Faro Coimbra braga Aveiro
            Console.WriteLine("   Número de elementos: " + cidades.Count + "."); // 8

        } // Fim da Função "Main()".

    } // Fim da classe "C170102_List_Strings_Cidades_Bruna".

} // Fim do namespace "UFCD5089_Turma04_Console.Cap17_Colecoes".