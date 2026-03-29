using System;

class Program
{
    static void Main()
    {
        char[,] tabuleiro = new char[3, 3];
        int jogadas = 0;
        bool ganhou = false;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                tabuleiro[i, j] = '-';
            }
        }

        while (jogadas < 9 && !ganhou)
        {
            Console.Clear();
            MostrarTabuleiro(tabuleiro);

            int jogador = (jogadas % 2 == 0) ? 1 : 2;
            char simbolo = (jogador == 1) ? 'X' : 'O';

            Console.WriteLine($"\nJogador {jogador} ({simbolo})");

            Console.Write("Linha (0,1,2): ");
            int linha = int.Parse(Console.ReadLine());

            Console.Write("Coluna (0,1,2): ");
            int coluna = int.Parse(Console.ReadLine());


            if (tabuleiro[linha, coluna] == '-')
            {
                tabuleiro[linha, coluna] = simbolo;
                jogadas++;

                ganhou = VerificarVitoria(tabuleiro, simbolo);
            }
            else
            {
                Console.WriteLine("Posição ocupada! Pressione qualquer tecla...");
                Console.ReadKey();
            }
        }

        Console.Clear();
        MostrarTabuleiro(tabuleiro);

        if (ganhou)
        {
            int jogador = (jogadas % 2 == 1) ? 1 : 2;
            Console.WriteLine($"\n🎉 Jogador {jogador} venceu!");
        }
        else
        {
            Console.WriteLine("\n🤝 Deu velha (empate)!");
        }
    }

    static void MostrarTabuleiro(char[,] t)
    {
        Console.WriteLine("JOGO DA VELHA\n");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($" {t[i, 0]} | {t[i, 1]} | {t[i, 2]} ");
            if (i < 2)
                Console.WriteLine("---+---+---");
        }
    }

    static bool VerificarVitoria(char[,] t, char s)
    {

        for (int i = 0; i < 3; i++)
        {
            if (t[i, 0] == s && t[i, 1] == s && t[i, 2] == s) return true;
            if (t[0, i] == s && t[1, i] == s && t[2, i] == s) return true;
        }


        if (t[0, 0] == s && t[1, 1] == s && t[2, 2] == s) return true;
        if (t[0, 2] == s && t[1, 1] == s && t[2, 0] == s) return true;

        return false;
    }
}