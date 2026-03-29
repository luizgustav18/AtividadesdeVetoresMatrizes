using System; 
class Porgam
{
    static void Main()
    {
        int[,] matriz = new int[5, 5];
        for (int i = 0; i < matriz.GetLength(0); i++) 
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.WriteLine($"Digite um valor para a Matriz [{i},{j}] : ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }
        Console.WriteLine(matriz[0, 0] + " " + matriz[1, 1] + " " + matriz[2, 2] + " " + matriz[3, 3] + " " + matriz[4, 4]);
    }
}