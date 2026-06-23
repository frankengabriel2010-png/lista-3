using System;

namespace Escola.ControleAcademico
{

public static class Questao10
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 10: BUSCA DE ESTUDANTE =====\n");

        const int qtdEstudantes = 8;
        string[] estudantes = new string[qtdEstudantes];

        for (int i = 0; i < qtdEstudantes; i++)
        {
            Console.WriteLine($"Informe o nome do estudante {i + 1}:");
            estudantes[i] = Console.ReadLine()!;
        }

        Console.WriteLine("\nInforme o nome para busca:");
        string nomeBusca = Console.ReadLine()!;

        int posicaoEncontrada = -1;
        for (int i = 0; i < qtdEstudantes; i++)
        {
            if (estudantes[i] == nomeBusca)
            {
                posicaoEncontrada = i + 1;
                break;
            }
        }

        if (posicaoEncontrada != -1)
            Console.WriteLine($"\nEstudante encontrado na posição {posicaoEncontrada}.");
        else
            Console.WriteLine("\nEstudante não encontrado.");

        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




