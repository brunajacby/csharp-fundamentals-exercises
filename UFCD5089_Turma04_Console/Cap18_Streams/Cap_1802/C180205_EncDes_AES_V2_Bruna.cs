//***************************************************************************
//* Capítulo 18 - Streams
//***************************************************************************
//* Encriptação e desencriptação
//* Algoritmo AES
//***************************************************************************
using System;
using System.IO;
using System.Security.Cryptography;

namespace UFCD5089_Turma04_Console.Cap18_Streams
{
    internal class C180205_EncDes_AES_V2_Bruna
    {
        static byte[] chaveAES;
        static byte[] vetorInicializacaoAES;

        //***************************************************************************
        //* Função EncriptaAES ()
        //***************************************************************************
        public static string EncriptaAES(string mensagemOriginal)
        {
            byte[] vetorBytesEncriptado =
                EncryptStringToBytes(mensagemOriginal, chaveAES, vetorInicializacaoAES);

            string mensagemEncriptada = Convert.ToBase64String(vetorBytesEncriptado);

            return mensagemEncriptada;
        } // Fim da função EncriptaAES()

        //***************************************************************************
        //* Função DesencriptaAES ()
        //***************************************************************************
        public static string DesencriptaAES(string mensagemEncriptada)
        {
            byte[] vetorBytesEncriptado = Convert.FromBase64String(mensagemEncriptada);

            string mensagemDesencriptada =
                DecryptStringFromBytes(vetorBytesEncriptado, chaveAES, vetorInicializacaoAES);

            return mensagemDesencriptada;
        } // Fim da função DesencriptaAES()

        //***************************************************************************
        //* Função "DefineOuCarregaChaveAES()"
        //***************************************************************************
        public static void DefineOuCarregaChaveAES()
        {

            string nomeFicheiroChave = "chave_iv_aes.txt";

            // Verificar se o ficheiro com as chaves já existe
            // e não está vazio
            if (File.Exists(nomeFicheiroChave) &&
                new FileInfo(nomeFicheiroChave).Length > 0)
            {
                // Carregar as linhas do ficheiro para um vetor de "strings"
                string[] linhas = File.ReadAllLines(nomeFicheiroChave);

                if (linhas.Length >= 2 &&
                    !string.IsNullOrWhiteSpace(linhas[0]) &&
                    !string.IsNullOrWhiteSpace(linhas[1])
                    )
                {
                    // Se as chaves existirem, carrega as chaves
                    chaveAES = Convert.FromBase64String(linhas[0]);
                    vetorInicializacaoAES = Convert.FromBase64String(linhas[1]);

                    Console.WriteLine("Chave e Vetor de Inicialização carregados!");
                    Console.WriteLine("Chave carregada: {0}.", linhas[0]);
                    Console.WriteLine("VI carregado: {0}.", linhas[1]);

                    return;
                }

            } // Fim do "if".


            // Definição de nova chave e novo vetor de inicialização.
            using (Aes aes = Aes.Create())
            {

                chaveAES = aes.Key;
                vetorInicializacaoAES = aes.IV;

                string chaveAES_Base64String = Convert.ToBase64String(chaveAES);
                string vetorI_Base64String = Convert.ToBase64String(vetorInicializacaoAES);

                Console.WriteLine($"Nova chave AES: {chaveAES_Base64String}.");
                Console.WriteLine($"Novo Vetor Inic. AES:"
                    + vetorI_Base64String + ".");

                File.WriteAllLines(nomeFicheiroChave,
                    new string[]
                    {
                        chaveAES_Base64String,
                        vetorI_Base64String
                    });

                Console.WriteLine("Chave e vetor guardados no ficheiro "
                    + nomeFicheiroChave + " com sucesso!.");
            }

        } // Fim da função "DefineOuCarregaChaveAES()".

        //***************************************************************************
        //* Função EncryptStringToByt ()"
        //***************************************************************************
        static byte[] EncryptStringToBytes(string plainText,
                                            byte[] key, byte[] iv)
        {
            byte[] encrypted;

            // Create an Aes object with the specified key and IV.
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a new MemoryStream object to contain the encrypted bytes.
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Create a CryptoStream object to perform the encryption.
                    using (CryptoStream cryptoStream
                        = new CryptoStream(memoryStream,
                        aes.CreateEncryptor(),
                        CryptoStreamMode.Write))
                    {
                        // Encrypt the plaintext.
                        using (StreamWriter streamWriter =
                            new StreamWriter(cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        encrypted = memoryStream.ToArray();
                    }
                }
            }

            return encrypted;
        } // Fim da função EncryptStringToBytes()

        //***************************************************************************
        //* Função DecryptStringFromBytes ()
        //***************************************************************************
        static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            string decrypted;

            // Create an Aes object with the specified key and IV.
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a new MemoryStream object to contain the decrypted bytes.
                using (MemoryStream memoryStream = new MemoryStream(cipherText))
                {
                    // Create a CryptoStream object to perform the decryption.
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        // Decrypt the ciphertext.
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            decrypted = streamReader.ReadToEnd();
                        }
                    }
                }
            }

            return decrypted;
        } // Fim da função DecryptStringFromBytes()

    } // Fim da classe C180205_EncDes_AES_V2_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams