using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap18_Streams.Cap_1802
{
    internal class C180201_EncDes_CifraJulioCesar_Bruna
    {
        // Função principal do programa
        public static void MainC180201(string[] args)
        {
            string mensagemOriginal = "";
            string mensagemEncriptada = "";
            string mensagemDesencriptada = "";

            // obter a mensagem a encriptar
            Console.Write("Qual a mensagem a encriptar? ");
            mensagemOriginal = Console.ReadLine();

            // encriptação
            mensagemEncriptada = EncriptaCifraJulioCesar(mensagemOriginal);
            Console.WriteLine($"Mensagem encriptada: {mensagemEncriptada}.");

            // desencriptação
            mensagemDesencriptada = DesencriptaCifraJulioCesar(mensagemEncriptada);
            Console.WriteLine($"Mensagem desencriptada: {mensagemDesencriptada}.");
        } // fim da função Main

        // Função EncriptaCifraJulioCesar
        public static string EncriptaCifraJulioCesar(string mensagemOriginal, int chave = 3)
        {
            char[] mensagemEncriptada = new char[mensagemOriginal.Length];

            for (int contaCaracter = 0; contaCaracter < mensagemOriginal.Length; contaCaracter++)
            {
                char letra = mensagemOriginal[contaCaracter];

                if (letra >= 'a' && letra <= 'w')
                {
                    mensagemEncriptada[contaCaracter] = (char)(letra + chave);
                }
                else if (letra >= 'A' && letra <= 'W')
                {
                    mensagemEncriptada[contaCaracter] = (char)(letra + chave);
                }
                else
                {
                    if (letra == 'x')
                        mensagemEncriptada[contaCaracter] = 'a';
                    else if (letra == 'y')
                        mensagemEncriptada[contaCaracter] = 'b';
                    else if (letra == 'z')
                        mensagemEncriptada[contaCaracter] = 'c';
                    else if (letra == 'X')
                        mensagemEncriptada[contaCaracter] = 'A';
                    else if (letra == 'Y')
                        mensagemEncriptada[contaCaracter] = 'B';
                    else if (letra == 'Z')
                        mensagemEncriptada[contaCaracter] = 'C';
                    else
                        mensagemEncriptada[contaCaracter] = letra;
                }
            } // fim do for

            return new string(mensagemEncriptada);
        } // fim da função EncriptaCifraJulioCesar

        // Função DesencriptaCifraJulioCesar
        public static string DesencriptaCifraJulioCesar(string mensagemEncriptada, int chave = 3)
        {
            char[] mensagemDesencriptada = new char[mensagemEncriptada.Length];

            for (int contaCaracter = 0; contaCaracter < mensagemEncriptada.Length; contaCaracter++)
            {
                char letra = mensagemEncriptada[contaCaracter];

                if (letra >= 'd' && letra <= 'z')
                {
                    mensagemDesencriptada[contaCaracter] = (char)(letra - chave);
                }
                else if (letra >= 'D' && letra <= 'Z')
                {
                    mensagemDesencriptada[contaCaracter] = (char)(letra - chave);
                }
                else
                {
                    if (letra == 'a')
                        mensagemDesencriptada[contaCaracter] = 'x';
                    else if (letra == 'b')
                        mensagemDesencriptada[contaCaracter] = 'y';
                    else if (letra == 'c')
                        mensagemDesencriptada[contaCaracter] = 'z';
                    else if (letra == 'A')
                        mensagemDesencriptada[contaCaracter] = 'X';
                    else if (letra == 'B')
                        mensagemDesencriptada[contaCaracter] = 'Y';
                    else if (letra == 'C')
                        mensagemDesencriptada[contaCaracter] = 'Z';
                    else
                        mensagemDesencriptada[contaCaracter] = letra;
                }
            } // fim do for

            return new string(mensagemDesencriptada);
        } // fim da função DesencriptaCifraJulioCesar

    } // Fim da classe C180201_EncDes_CifraJulioCesar_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams