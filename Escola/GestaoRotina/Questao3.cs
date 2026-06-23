using System;

namespace Escola.GestaoRotina
{

public static class Questao3
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 3: GASTOS DA SEMANA =====\n");

        const int diasDaSemana = 7;
        double[] gastos = new double[diasDaSemana];

        for (int i = 0; i < diasDaSemana; i++)
        {
            Console.WriteLine($"Informe o gasto do dia {i + 1}:");
            gastos[i] = double.Parse(Console.ReadLine()!);
        }

        double totalGasto = 0;
        double maiorGasto = gastos[0];
        double menorGasto = gastos[0];

        for (int i = 0; i < diasDaSemana; i++)
        {
            totalGasto += gastos[i];
            if (gastos[i] > maiorGasto)
                maiorGasto = gastos[i];
            if (gastos[i] < menorGasto)
                menorGasto = gastos[i];
        }

        double mediaGastos = totalGasto / diasDaSemana;

        Console.WriteLine($"\nTotal gasto na semana: R$ {totalGasto:F2}");
        Console.WriteLine($"Média diária de gastos: R$ {mediaGastos:F2}");
        Console.WriteLine($"Maior gasto: R$ {maiorGasto:F2}");
        Console.WriteLine($"Menor gasto: R$ {menorGasto:F2}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




