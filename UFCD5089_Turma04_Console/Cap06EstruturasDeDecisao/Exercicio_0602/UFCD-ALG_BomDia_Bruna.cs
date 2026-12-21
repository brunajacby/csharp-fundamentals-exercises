//**********************************************************************************
// Capítulo 6 - Exercício 02 - Bom dia ou boa tarde (versão com "switch")
//**********************************************************************************
// Enunciado: elabore um programa que, de acordo com a
// hora do momento, afixe uma
//          mensagem de bom dia ou de boa tarde.
//**********************************************************************************
// Top-Down Approach:
//      1. Extrair a hora corrente da data de hoje.
//      2. Determinar o conteúdo da mensagem, comparando a
//         hora corrente com o meio-dia.
//      3. Escrever a mensagem.
//**********************************************************************************
// Pseudo-código:
// HoraCorrente := DataCorrente.Agora.Hora
// Se HoraCorrente < MeioDia
//      Então Msg := "Bom dia"
//      Senão Msg := "Boa tarde"
// FimSe
// Escrever(Msg)
//**********************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD5089_Turma04_Console.Cap06EstruturasDeDecisao.Exercicio_0602
{
    internal class UFCD_ALG_BomDia_Bruna
    {
        // Função principal do programa.
        static void MainEx060102(string[] args)
        {
            // 01. Dados
            const int MeioDia = 12;                     // Hora de referência.
            int HoraCorrente = DateTime.Now.Hour;       // Hora atual do computador (0 a 23).
            string Msg = "";                            // Mensagem a mostrar.

            // 02. Algoritmo
            // Instrução de seleção "switch": avalia se a hora é antes do meio-dia.
            switch (HoraCorrente < MeioDia)
            {
                case true:                              // Antes das 12h.
                    Msg = "Bom dia!"; break;
                default:                                // A partir das 12h.
                    Msg = "Boa tarde!"; break;
            } // Fim do "switch".

            // 03. Resultado
            Console.WriteLine(Msg);
            Console.ReadLine();                         // -> espera que carregue em Enter

        } // Fim da função "Main()".
    } // Fim da classe.
} // Fim do "namespace".