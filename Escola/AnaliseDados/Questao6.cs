using System;

namespace Escola.AnaliseDados
{

public static class Questao6
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 6: ANÁLISE DE NÚMEROS INTEIROS =====\n");

        const int qtdNumeros = 10;
        int[] numeros = new int[qtdNumeros];

        for (int i = 0; i < qtdNumeros; i++)
        {
            Console.WriteLine("Informe um número inteiro:");
            numeros[i] = int.Parse(Console.ReadLine()!);
        }

        int positivos = 0, negativos = 0, zeros = 0, pares = 0, impares = 0;

        for (int i = 0; i < qtdNumeros; i++)
        {
            if (numeros[i] > 0)
                positivos++;
            else if (numeros[i] < 0)
                negativos++;
            else
                zeros++;

            if (numeros[i] % 2 == 0)
                pares++;
            else
                impares++;
        }

        Console.WriteLine($"\nQuantidade de positivos: {positivos}");
        Console.WriteLine($"Quantidade de negativos: {negativos}");
        Console.WriteLine($"Quantidade de zeros: {zeros}");
        Console.WriteLine($"Quantidade de pares: {pares}");
        Console.WriteLine($"Quantidade de ímpares: {impares}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




