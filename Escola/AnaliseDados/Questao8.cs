using System;

namespace Escola.AnaliseDados
{

public static class Questao8
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 8: PESQUISA DE PREFERÊNCIA =====\n");
        Console.WriteLine("Opções:");
        Console.WriteLine("1 - Pizza");
        Console.WriteLine("2 - Hambúrguer");
        Console.WriteLine("3 - Pastel\n");

        const int qtdEstudantes = 12;
        int[] votos = new int[qtdEstudantes];
        int votosPizza = 0, votosHamburger = 0, votosPastel = 0;

        for (int i = 0; i < qtdEstudantes; i++)
        {
            Console.WriteLine($"Informe o voto do estudante {i + 1} (1, 2 ou 3):");
            votos[i] = int.Parse(Console.ReadLine()!);
        }

        for (int i = 0; i < qtdEstudantes; i++)
        {
            if (votos[i] == 1)
                votosPizza++;
            else if (votos[i] == 2)
                votosHamburger++;
            else if (votos[i] == 3)
                votosPastel++;
        }

        Console.WriteLine($"\nVotos para Pizza: {votosPizza}");
        Console.WriteLine($"Votos para Hambúrguer: {votosHamburger}");
        Console.WriteLine($"Votos para Pastel: {votosPastel}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




