using System;
using Labirint.Backend;

namespace Labirint.Frontend
{
    public static class Renderer
    {
        public static void Draw()
        {
            for (int y = 0; y < GameLogic.Height; y++)
            {
                for (int x = 0; x < GameLogic.Width; x++)
                {
                    if (y == GameLogic.DogY && x == GameLogic.DogX)
                    {
                        Console.Write(GameLogic.Dog);
                    }
                    else
                    {
                        Console.Write(GameLogic.Field[y][x]);
                    }
                }
                Console.WriteLine();
            }
        }
    }
}

