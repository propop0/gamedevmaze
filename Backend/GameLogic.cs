using System;

namespace Labirint.Backend
{
    public static class GameLogic
    {
        private const int BlockFrequency = 28;
        private const char DogSymbol = '@';
        private const int WidthValue = 10;
        private const int HeightValue = 12;

        private static readonly Random Random = new();

        private static char[][] _field = Array.Empty<char[]>();
        private static int _dogX;
        private static int _dogY;
        private static int _finishX;
        private static int _finishY;
        private static bool _reachedFinish;

        public static char[][] Field => _field;
        public static int Width => WidthValue;
        public static int Height => HeightValue;
        public static int DogX => _dogX;
        public static int DogY => _dogY;
        public static char Dog => DogSymbol;

        public static void GenerateField()
        {
            _field = new char[Height][];
            for (int y = 0; y < Height; y++)
            {
                _field[y] = new char[Width];
                for (int x = 0; x < Width; x++)
                {
                    int randomValue = Random.Next(0, 100);
                    _field[y][x] = randomValue < BlockFrequency ? '#' : '.';
                }
            }

            _finishX = Random.Next(0, Width);
            _finishY = Random.Next(0, Height);
            _field[_finishY][_finishX] = 'Д';
        }

        public static void PlaceDog()
        {
            _dogX = Random.Next(0, Width);
            _dogY = Random.Next(0, Height);
        }

        public static void Generate()
        {
            _reachedFinish = false;
            GenerateField();
            PlaceDog();
        }

        public static bool IsEndGame()
        {
            return _reachedFinish;
        }

        public static bool IsWalkable(int x, int y)
        {
            return _field[y][x] != '#';
        }

        public static bool CanGoTo(int newX, int newY)
        {
            if (newX < 0 || newY < 0 || newX >= Width || newY >= Height)
            {
                return false;
            }

            if (!IsWalkable(newX, newY))
            {
                return false;
            }

            return true;
        }

        public static void GoTo(int newX, int newY)
        {
            _dogX = newX;
            _dogY = newY;
        }

        public static void TryGoTo(int newX, int newY)
        {
            if (CanGoTo(newX, newY))
            {
                GoTo(newX, newY);
            }
        }

        public static void CheckFinish()
        {
            if (_dogX == _finishX && _dogY == _finishY)
            {
                _reachedFinish = true;
            }
        }

        public static void Logic(int dx, int dy)
        {
            TryGoTo(_dogX + dx, _dogY + dy);
            CheckFinish();
        }
    }
}

