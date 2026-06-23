using System;

namespace Escola.GerenciadorVendas
{

public static class Questao7
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 7: PRODUTOS E PREÇOS =====\n");

        const int qtdProdutos = 5;
        string[] produtos = new string[qtdProdutos];
        double[] precos = new double[qtdProdutos];

        for (int i = 0; i < qtdProdutos; i++)
        {
            Console.WriteLine($"Informe o nome do produto {i + 1}:");
            produtos[i] = Console.ReadLine()!;
            Console.WriteLine($"Informe o preço do produto {i + 1}:");
            precos[i] = double.Parse(Console.ReadLine()!);
        }

        double maiorPreco = precos[0];
        double menorPreco = precos[0];
        int indiceMaiorPreco = 0;
        int indiceMenorPreco = 0;
        double somaPrecos = 0;

        for (int i = 0; i < qtdProdutos; i++)
        {
            somaPrecos += precos[i];

            if (precos[i] > maiorPreco)
            {
                maiorPreco = precos[i];
                indiceMaiorPreco = i;
            }

            if (precos[i] < menorPreco)
            {
                menorPreco = precos[i];
                indiceMenorPreco = i;
            }
        }

        Console.WriteLine($"\nProduto mais caro: {produtos[indiceMaiorPreco]}");
        Console.WriteLine($"Preço do produto mais caro: R$ {maiorPreco:F2}");
        Console.WriteLine($"Produto mais barato: {produtos[indiceMenorPreco]}");
        Console.WriteLine($"Preço do produto mais barato: R$ {menorPreco:F2}");
        Console.WriteLine($"Total dos preços: R$ {somaPrecos:F2}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




