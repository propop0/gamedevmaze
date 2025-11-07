using System;
using Labirint.Backend;

namespace Labirint.Frontend
{
    public static class Renderer
    {
        public static void draw()
        {
            for (int i = 0; i < GameLogic.height; i++)
            {
                for (int j = 0; j < GameLogic.width; j++)
                {
                    if (i == GameLogic.dogY && j == GameLogic.dogX)
                    {
                        Console.Write(GameLogic.dog);
                    }
                    else
                    {
                        Console.Write(GameLogic.field[i][j]);
                    }
                }
                Console.WriteLine();
            }
        }
    }
}

