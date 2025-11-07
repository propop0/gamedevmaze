using System;
using Labirint.Backend;
using Labirint.Frontend;

namespace Labirint
{
    class Program
    {
        // input
        static int _dx = 0;
        static int _dy = 0;

        static (int, int) GetInput()
        {
            int dx = 0, dy = 0;
            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                return (0, 0);
            }

            string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return (0, 0);
            }

            string firstSymbol = parts[0];

            if (firstSymbol == "W" || firstSymbol == "w")
            {
                dy = -1;
            }
            if (firstSymbol == "A" || firstSymbol == "a")
            {
                dx = -1;
            }
            if (firstSymbol == "S" || firstSymbol == "s")
            {
                dy = 1;
            }
            if (firstSymbol == "D" || firstSymbol == "d")
            {
                dx = 1;
            }

            return (dx, dy);
        }

        static void Main()
        {
            GameLogic.Generate();
            Renderer.Draw();

            while (!GameLogic.IsEndGame())
            {
                (_dx, _dy) = GetInput();
                GameLogic.Logic(_dx, _dy);
                Renderer.Draw();
            }

            Console.WriteLine("УИИИИИИИИИ");
        }
    }
}
