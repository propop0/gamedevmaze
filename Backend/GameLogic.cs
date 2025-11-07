using System;

namespace Labirint.Backend
{
    public static class GameLogic
    {
        // field
        public static char[][] field = new char[][] { };
        public static int width = 10;
        public static int height = 12;

        public static int block_freq = 28;

        // dog
        public static char dog = '@';
        public static int dogX = 0;
        public static int dogY = 0;

        // фініш
        public static int finishX = 0;
        public static int finishY = 0;

        public static bool reached_finish = false;

        public static void generate_field()
        {
            field = new char[height][];
            for (int i = 0; i < height; i++)
            {
                field[i] = new char[width];
                for (int j = 0; j < width; j++)
                {
                    int rand_num = new Random().Next(0, 100);
                    if (rand_num < block_freq)
                    {
                        field[i][j] = '#';
                    }
                    else
                    {
                        field[i][j] = '.';
                    }
                }
            }

            finishX = new Random().Next(0, width);
            finishY = new Random().Next(0, height);
            field[finishY][finishX] = 'Д';
        }

        public static void place_dog()
        {
            dogX = new Random().Next(0, width);
            dogY = new Random().Next(0, height);
        }

        public static void generate()
        {
            generate_field();
            place_dog();
        }

        public static bool is_end_game()
        {
            return reached_finish;
        }

        public static bool is_walkable(int X, int Y)
        {
            if (field[Y][X] == '#')
            {
                return false;
            }
            return true;
        }

        public static bool can_go_to(int newX, int newY)
        {
            if (newX < 0 || newY < 0 || newX >= width || newY >= height)
            {
                return false;
            }
            if (!is_walkable(newX, newY))
            {
                return false;
            }
            return true;
        }

        public static void go_to(int newX, int newY)
        {
            dogX = newX;
            dogY = newY;
        }

        public static void try_go_to(int newX, int newY)
        {
            if (can_go_to(newX, newY))
            {
                go_to(newX, newY);
            }
        }

        public static void check_finish()
        {
            if (dogX == finishX && dogY == finishY)
            {
                reached_finish = true;
            }
        }

        public static void logic(int dx, int dy)
        {
            try_go_to(dogX + dx, dogY + dy);
            check_finish();
        }
    }
}

