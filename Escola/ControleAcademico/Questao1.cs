using System;

namespace Escola.ControleAcademico
{

public static class Questao1
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 1: CALCULAR MÉDIA DE NOTAS =====\n");

        const int qtdNotas = 5;
        double[] notas = new double[qtdNotas];

        double soma = 0;
        for (int i = 0; i < qtdNotas; i++)
        {
            Console.WriteLine("Informe a nota:");
            notas[i] = double.Parse(Console.ReadLine()!);
            soma += notas[i];
        }

        double media = soma / qtdNotas;

        Console.WriteLine($"\nSoma das notas: {soma}");
        Console.WriteLine($"Média final: {media}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




