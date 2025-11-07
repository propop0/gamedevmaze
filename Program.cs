using System;
using Labirint.Backend;
using Labirint.Frontend;

namespace Labirint
{
    class Program
    {
        // input
        static int dx = 0;
        static int dy = 0;

        static (int, int) get_input()
        {
            int dx = 0, dy = 0;
            string? inp = Console.ReadLine();
            if (inp == null || inp.Length == 0)
            {
                return (0, 0);
            }

            string[] parts = inp.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return (0, 0);
            }

            string first_symbol = parts[0];

            if (first_symbol == "W" || first_symbol == "w")
            {
                dy = -1;
            }
            if (first_symbol == "A" || first_symbol == "a")
            {
                dx = -1;
            }
            if (first_symbol == "S" || first_symbol == "s")
            {
                dy = 1;
            }
            if (first_symbol == "D" || first_symbol == "d")
            {
                dx = 1;
            }

            return (dx, dy);
        }

        static void Main()
        {
            GameLogic.generate();
            Renderer.draw();

            while (!GameLogic.is_end_game())
            {
                (dx, dy) = get_input();
                GameLogic.logic(dx, dy);
                Renderer.draw();
            }

            Console.WriteLine("УИИИИИИИИИ");
        }
    }
}
