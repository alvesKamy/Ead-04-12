using System;
using _04_12;

class Program
{
    static void Main(string[] args)
    {
        Produto produto = null;
        int opcao = 0;

        while (opcao != 4)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Exibir produto");
            Console.WriteLine("3 - Exibir valor total em estoque");
            Console.WriteLine("4 - Sair");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    produto = new Produto();

                    Console.WriteLine("Entre com os dados do produto.");

                    Console.Write("Nome: ");
                    produto.Nome = Console.ReadLine();

                    Console.Write("Preço: ");
                    produto.Preco = double.Parse(Console.ReadLine());

                    Console.Write("Quantidade: ");
                    produto.Quantidade = int.Parse(Console.ReadLine());

                    Console.WriteLine("Produto cadastrado!");
                    break;

                case 2:
                    if (produto == null)
                    {
                        Console.WriteLine("Nenhum produto cadastrado.");
                    }
                    else
                    {
                        Console.WriteLine("===== DADOS DO PRODUTO =====");
                        Console.WriteLine("Nome: " + produto.Nome);
                        Console.WriteLine("Preço: " + produto.Preco);
                        Console.WriteLine("Quantidade: " + produto.Quantidade);
                    }
                    break;

                case 3:
                    if (produto == null)
                    {
                        Console.WriteLine("Nenhum produto cadastrado.");
                    }
                    else
                    {
                        Console.WriteLine("Valor total em estoque: " + produto.ValorTotal());
                    }
                    break;

                case 4:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}
