using System;
class Program
{
    static void Main()
    {
        string [] nome = new string[5];
        double[,] notas = new double[5, 3];
        double[] media = new double[5];

        Console.WriteLine("Digtte o nome do aluno: ");
        for(int i = 0; i< nome.Length; i++)
        {
            nome[i] = (Console.ReadLine());
        }
        Console.WriteLine("Digite as notas do aluno: ");
        for(int i =0; i< notas.GetLength(0); i++)
        {
            for(int j = 0; j< notas.GetLength(1); j++)
            {
                Console.Write($"Nota {j + 1} do aluno {nome[i]}: ");
                notas[i, j] = double.Parse(Console.ReadLine());
            }
        }
        for (int i = 0; i < media.GetLength(0); i++)
        {
            double soma = 0;

            for (int j = 0; j < notas.GetLength(1); j++)
            {
                soma += notas[i, j];
            }

            media[i] = soma / 3;
        }
        Console.Clear();
        Console.WriteLine("Relatorio dos Alunos:\n");
        for (int i = 0; i < nome.Length; i++)
        {
            if (media[i] >= 7)
                Console.ForegroundColor = ConsoleColor.Blue;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Aluno: " + nome[i]);
            Console.Write("Notas: ");

            for (int j = 0; j < notas.GetLength(1); j++)
            {
                Console.Write(notas[i, j]+ "| ");
            }

            Console.WriteLine("\nMédia: " + media[i].ToString("F2"));

            if (media[i] >= 7)
                Console.WriteLine("Situação: APROVADO\n");
            else
                Console.WriteLine("Situação: REPROVADO\n");

            Console.ResetColor();
        }

    }
}