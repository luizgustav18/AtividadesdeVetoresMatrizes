using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[] precos = new double[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Digite o nome do produto {i + 1}: ");
            nomes[i] = Console.ReadLine();

            Console.Write($"Digite o preço do produto {i + 1}: R$ ");
            precos[i] = double.Parse(Console.ReadLine());

            Console.WriteLine();
        }

        Console.Write("Digite o valor máximo para pesquisa: R$ ");
        double valorMaximo = double.Parse(Console.ReadLine());

        Console.WriteLine("\n=Produtos até R$ " + valorMaximo.ToString("F2") + " =");

        bool encontrou = false;
        for (int i = 0; i < 10; i++)
        {
            if (precos[i] <= valorMaximo)
            {
                Console.WriteLine($"Produto: {nomes[i]} | Preço: R$ {precos[i]:F2}");
                encontrou = true;
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhum produto encontrado com esse valor.");
        }
    }
}
