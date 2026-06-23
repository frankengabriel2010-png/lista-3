using System;
using Escola.ControleAcademico;
using Escola.GestaoRotina;
using Escola.AnaliseDados;
using Escola.GerenciadorVendas;

namespace Escola
{

public class Menu
{
    public static void Exibir()
    {
        bool executando = true;

        while (executando)
        {
            Console.Clear();
            Console.WriteLine("========== MENU PRINCIPAL ==========");
            Console.WriteLine("1 - Média de notas");
            Console.WriteLine("2 - Controle de Idade da Turma");
            Console.WriteLine("3 - Gastos da Semana");
            Console.WriteLine("4 - Horas de Estudo");
            Console.WriteLine("5 - Temperaturas Registradas");
            Console.WriteLine("6 - Análise de Números Inteiros");
            Console.WriteLine("7 - Produtos e Preços");
            Console.WriteLine("8 - Pesquisa de Preferência");
            Console.WriteLine("9 - Lista de Tarefas");
            Console.WriteLine("10 - Busca de Estudante");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("====================================");
            Console.Write("\nEscolha uma opção: ");

            string? opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Questao1.Executar();
                    break;
                case "2":
                    Questao2.Executar();
                    break;
                case "3":
                    Questao3.Executar();
                    break;
                case "4":
                    Questao4.Executar();
                    break;
                case "5":
                    Questao5.Executar();
                    break;
                case "6":
                    Questao6.Executar();
                    break;
                case "7":
                    Questao7.Executar();
                    break;
                case "8":
                    Questao8.Executar();
                    break;
                case "9":
                    Questao9.Executar();
                    break;
                case "10":
                    Questao10.Executar();
                    break;
                case "0":
                    executando = false;
                    Console.WriteLine("\nAté logo!");
                    break;
                default:
                    Console.WriteLine("\nOpção inválida! Pressione ENTER para voltar ao menu...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
}





