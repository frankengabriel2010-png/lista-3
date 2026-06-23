using System;

namespace Escola.GestaoRotina
{

public static class Questao9
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 9: LISTA DE TAREFAS =====\n");
        Console.WriteLine("Prioridades:");
        Console.WriteLine("1 - Baixa");
        Console.WriteLine("2 - Média");
        Console.WriteLine("3 - Alta\n");

        const int qtdTarefas = 5;
        string[] tarefas = new string[qtdTarefas];
        int[] prioridades = new int[qtdTarefas];
        int tarefasBaixa = 0, tarefasMedia = 0, tarefasAlta = 0;

        for (int i = 0; i < qtdTarefas; i++)
        {
            Console.WriteLine($"Informe o nome da tarefa {i + 1}:");
            tarefas[i] = Console.ReadLine()!;
            Console.WriteLine($"Informe a prioridade da tarefa {i + 1} (1, 2 ou 3):");
            prioridades[i] = int.Parse(Console.ReadLine()!);
        }

        for (int i = 0; i < qtdTarefas; i++)
        {
            if (prioridades[i] == 1)
                tarefasBaixa++;
            else if (prioridades[i] == 2)
                tarefasMedia++;
            else if (prioridades[i] == 3)
                tarefasAlta++;
        }

        Console.WriteLine($"\nTarefas de baixa prioridade: {tarefasBaixa}");
        Console.WriteLine($"Tarefas de média prioridade: {tarefasMedia}");
        Console.WriteLine($"Tarefas de alta prioridade: {tarefasAlta}");
        Console.WriteLine("\nTarefas de alta prioridade:");

        for (int i = 0; i < qtdTarefas; i++)
        {
            if (prioridades[i] == 3)
                Console.WriteLine($"- {tarefas[i]}");
        }

        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




