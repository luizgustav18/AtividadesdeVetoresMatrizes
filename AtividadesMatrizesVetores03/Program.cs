using System; 
class Program
{
    static void Main()
    {
       
        int[,] matriz = new int[3, 5];

         

        for(int i =0; i  < matriz.GetLength(0); i++)
        {
            for(int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.WriteLine($"Digite um valor para a Matriz [{i},{j}] : ");
                matriz[i,j] = int.Parse(Console.ReadLine());
                
            }
        }
        for (int i =0; i < matriz.GetLength(0); i++)
        {
            int soma = 0;
            for (int j = 0;j < matriz.GetLength(1); j++)
            {
                soma += matriz[i, j];
            }
            Console.WriteLine("Soma da linha " + i + ": " + soma);
        }
    }
}