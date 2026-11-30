using System;

namespace Undermine.Core
{
    public readonly struct Difficulty : IEquatable<Difficulty>
    {
        public const int MinSize = 5;
        public const int MaxSize = 30;
        public const float MaxDensity = 0.35f;

        public static readonly Difficulty Skirmish = new Difficulty("Skirmish", 9, 9, 10);
        public static readonly Difficulty Siege = new Difficulty("Siege", 16, 16, 40);
        public static readonly Difficulty Conquest = new Difficulty("Conquest", 30, 16, 99);
        public static readonly Difficulty[] Presets = { Skirmish, Siege, Conquest };

        public readonly string Name;
        public readonly int Width;
        public readonly int Height;
        public readonly int Mines;

        public bool IsCustom => Name == "Custom";

        private Difficulty(string name, int width, int height, int mines)
        {
            Name = name;
            Width = width;
            Height = height;
            Mines = mines;
        }

        public static Difficulty Custom(int width, int height, int mines)
        {
            width = Clamp(width, MinSize, MaxSize);
            height = Clamp(height, MinSize, MaxSize);
            mines = Clamp(mines, 1, MaxMines(width, height));
            return new Difficulty("Custom", width, height, mines);
        }

        public static int MaxMines(int width, int height) => Math.Max(1, (int)(width * height * MaxDensity));

        public Board CreateBoard(int? seed = null, bool noGuess = false) => new Board(Width, Height, Mines, seed, noGuess);

        public bool Equals(Difficulty other) =>
            Name == other.Name && Width == other.Width && Height == other.Height && Mines == other.Mines;

        public override bool Equals(object obj) => obj is Difficulty other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Name, Width, Height, Mines);
        public override string ToString() => $"{Name} {Width}x{Height}, {Mines} mines";

        private static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
    }
}
