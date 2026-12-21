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
    internal class C180204_EncDes_AES_V1_Bruna
    {
        //***************************************************************************
        //* Função principal do programa
        //***************************************************************************
        static void MainC180204(string[] args)
        {
            // Mensagem a encriptar
            string original = "Olá mundo!";
            // Resultado da encriptação em vetor de bytes
            byte[] encrypted;
            // Resultado da desencriptação em cadeia de caracteres (string)
            string decrypted;

            using (Aes aes = Aes.Create())
            {
                // aes.Key: chave da encriptação
                // aes.IV: vetor de inicialização - tem o mesmo tamanho que a chave
                // e é usado juntamente com a chave para aumentar a segurança do algoritmo

                // Encrypt the string
                encrypted = EncryptStringToBytes(original, aes.Key, aes.IV);
                Console.WriteLine("Encrypted: {0}", Convert.ToBase64String(encrypted));

                // Decrypt the bytes
                decrypted = DecryptStringFromBytes(encrypted, aes.Key, aes.IV);
                Console.WriteLine("Decrypted: {0}", decrypted);
            }
        } // Fima da função Main()".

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

    } // Fim da classe C180204_EncDes_AES_Bruna
} // Fim do namespace UFCD5089_Turma04_Console.Cap18_Streams