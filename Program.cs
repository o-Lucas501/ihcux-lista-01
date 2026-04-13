/******************************************************************************

Welcome to GDB Online.
GDB online is an online compiler and debugger tool for C, C++, Python, Java, PHP, Ruby, Perl,
C#, OCaml, VB, Swift, Pascal, Fortran, Haskell, Objective-C, Assembly, HTML, CSS, JS, SQLite, Prolog.
Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
/*
Heurísticas de Nielsen aplicadas:

#1 Visibilidade do Status:
- Mensagens como "[Passo 1 de 3]" indicam claramente em qual etapa o usuário está.

#3 Controle e Liberdade:
- O usuário pode digitar "voltar" para retornar à etapa anterior
- Pode digitar "cancelar" a qualquer momento para encerrar o pedido

#9 Ajuda e Diagnóstico de Erros:
- Mensagens específicas para erros, como código fora do intervalo permitido
- Orientações claras sobre o que fazer
*/

using System;

class Program
{
    static void Main()
    {
        int codigoProduto = 0;
        int quantidade = 0;

        while (true)
        {
            // PASSO 1 - Seleção do Produto
            while (true)
            {
                Console.WriteLine("\n[Passo 1 de 3] Seleção de Produto");
                Console.Write("Digite o código do produto (1 a 10): ");
                string entrada = Console.ReadLine().ToLower();

                if (entrada == "cancelar")
                {
                    Console.WriteLine("Pedido cancelado.");
                    return;
                }

                if (entrada == "voltar")
                {
                    Console.WriteLine("Você já está no primeiro passo.");
                    continue;
                }

                if (int.TryParse(entrada, out codigoProduto))
                {
                    if (codigoProduto >= 1 && codigoProduto <= 10)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"Código {codigoProduto} não encontrado. Nossos códigos vão de 1 a 10. Tente novamente.");
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Digite um número entre 1 e 10, ou 'cancelar'.");
                }
            }

            // PASSO 2 - Quantidade
            while (true)
            {
                Console.WriteLine("\n[Passo 2 de 3] Quantidade");
                Console.Write("Digite a quantidade: ");
                string entrada = Console.ReadLine().ToLower();

                if (entrada == "cancelar")
                {
                    Console.WriteLine("Pedido cancelado.");
                    return;
                }

                if (entrada == "voltar")
                {
                    break; // volta para passo 1
                }

                if (int.TryParse(entrada, out quantidade))
                {
                    if (quantidade > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("A quantidade deve ser maior que zero.");
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Digite um número válido.");
                }
            }

            // Se usuário escolheu voltar no passo 2
            if (quantidade == 0)
            {
                continue;
            }

            // PASSO 3 - Confirmação
            while (true)
            {
                Console.WriteLine("\n[Passo 3 de 3] Confirmação");
                Console.WriteLine($"Produto: {codigoProduto}");
                Console.WriteLine($"Quantidade: {quantidade}");
                Console.Write("Confirmar pedido? (sim/voltar/cancelar): ");

                string entrada = Console.ReadLine().ToLower();

                if (entrada == "cancelar")
                {
                    Console.WriteLine("Pedido cancelado.");
                    return;
                }

                if (entrada == "voltar")
                {
                    quantidade = 0;
                    break; // volta para passo 2
                }

                if (entrada == "sim")
                {
                    Console.WriteLine("Pedido realizado com sucesso!");
                    return;
                }
                else
                {
                    Console.WriteLine("Opção inválida. Digite 'sim', 'voltar' ou 'cancelar'.");
                }
            }
        }
    }
}