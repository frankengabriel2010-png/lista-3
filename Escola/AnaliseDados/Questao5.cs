using System;

namespace Escola.AnaliseDados
{

public static class Questao5
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 5: TEMPERATURAS REGISTRADAS =====\n");

        const int qtdDias = 6;
        double[] temperaturas = new double[qtdDias];

        for (int i = 0; i < qtdDias; i++)
        {
            Console.WriteLine($"Informe a temperatura {i + 1}:");
            temperaturas[i] = double.Parse(Console.ReadLine()!);
        }

        double soma = 0;
        double maiorTemp = temperaturas[0];
        double menorTemp = temperaturas[0];

        for (int i = 0; i < qtdDias; i++)
        {
            soma += temperaturas[i];
            if (temperaturas[i] > maiorTemp)
                maiorTemp = temperaturas[i];
            if (temperaturas[i] < menorTemp)
                menorTemp = temperaturas[i];
        }

        double media = soma / qtdDias;
        int diasAcimaMedia = 0;

        for (int i = 0; i < qtdDias; i++)
        {
            if (temperaturas[i] > media)
                diasAcimaMedia++;
        }

        Console.WriteLine($"\nMédia das temperaturas: {media:F1}");
        Console.WriteLine($"Dias acima da média: {diasAcimaMedia}");
        Console.WriteLine($"Maior temperatura: {maiorTemp:F1}");
        Console.WriteLine($"Menor temperatura: {menorTemp:F1}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




