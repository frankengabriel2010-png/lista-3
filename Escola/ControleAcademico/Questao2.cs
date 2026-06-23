using System;

namespace Escola.ControleAcademico
{

public static class Questao2
{
    public static void Executar()
    {
        Console.Clear();
        Console.WriteLine("===== QUESTÃO 2: CONTROLE DE IDADE DA TURMA =====\n");

        const int qtdEstudantes = 8;
        int[] idades = new int[qtdEstudantes];
        int menoresDeIdade = 0;
        int maioresDeIdade = 0;

        for (int i = 0; i < qtdEstudantes; i++)
        {
            Console.WriteLine("Informe a idade do estudante:");
            idades[i] = int.Parse(Console.ReadLine()!);
        }

        for (int i = 0; i < qtdEstudantes; i++)
        {
            if (idades[i] < 18)
                menoresDeIdade++;
            else
                maioresDeIdade++;
        }

        Console.WriteLine($"\nQuantidade de menores de idade: {menoresDeIdade}");
        Console.WriteLine($"Quantidade de maiores de idade: {maioresDeIdade}");
        Console.WriteLine("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
    }
}
}




