using System;
class Program
{
    static void Main()
    {
       
        int[] vetor = new int[15];
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write("Digte o valor para o vetor: ");
            vetor[i] = int.Parse(Console.ReadLine());
           
        }
        Console.Clear();

        for (int i = 0; i< vetor.Length; i++)
        {
            if (vetor[i] % 2 == 0)
            {
                Console.WriteLine("Números pares do vetor: " + vetor[i]);
            }
        }

    }
}