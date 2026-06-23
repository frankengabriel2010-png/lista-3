using System;

namespace Escola.GestaoRotina
{

public static class Questao4
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 4: HORAS DE ESTUDO =====\n");

        const int diasDaSemana = 7;
        const double metaDiaria = 2.0;
        double[] horas = new double[diasDaSemana];

        for (int i = 0; i < diasDaSemana; i++)
        {
            Console.WriteLine($"Informe as horas estudadas no dia {i + 1}:");
            horas[i] = double.Parse(Console.ReadLine()!);
        }

        double totalHoras = 0;
        int diasComMeta = 0;
        int diasSemMeta = 0;

        for (int i = 0; i < diasDaSemana; i++)
        {
            totalHoras += horas[i];
            if (horas[i] >= metaDiaria)
                diasComMeta++;
            else
                diasSemMeta++;
        }

        Console.WriteLine($"\nTotal de horas estudadas: {totalHoras}");
        Console.WriteLine($"Dias com meta atingida: {diasComMeta}");
        Console.WriteLine($"Dias com meta não atingida: {diasSemMeta}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




