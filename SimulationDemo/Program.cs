using System;

class Program
{
    static int width = 20;
    static int height = 10;

    static int playerX = 5;
    static int playerY = 5;

    static void Main()
    {
        Console.CursorVisible = false;

        while (true)
        {
            Draw();

            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                HandleInput(key);
            }

            System.Threading.Thread.Sleep(50);
        }
    }

    static void Draw()
    {
        Console.Clear();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == playerX && y == playerY)
                    Console.Write("o");
                else
                    Console.Write(".");
            }
            Console.WriteLine();
        }
    }

    static void HandleInput(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.W:
                if (playerY > 0)
                    playerY--;
                break;

            case ConsoleKey.S:
                if (playerY < height - 1)
                    playerY++;
                break;

            case ConsoleKey.A:
                if (playerX > 0)
                    playerX--;
                break;

            case ConsoleKey.D:
                if (playerX < width - 1)
                    playerX++;
                break;
        }
    }
}
