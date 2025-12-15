using System.Drawing;

namespace llo
{
    public static class GameSettings
    {
        public static int Width { get; set; } = 20;
        public static int Height { get; set; } = 20;
        public static int CellSize { get; set; } = 20;

        public static Color GridColor { get; set; } = Color.FromArgb(40, Color.Gray);
        public static Color BackgroundColor { get; set; } = Color.Black;
        public static Color SnakeColor { get; set; } = Color.LimeGreen;
        public static Color HeadColor { get; set; } = Color.Green;
        public static Color FoodColor { get; set; } = Color.Red;

        public static int BaseSpeed { get; set; } = 120;
        public static int LowSpeed { get; set; } = 200;
        public static int FastSpeed { get; set; } = 70;

        public static int FoodPoints { get; set; } = 10;
        public static int BonusPoints { get; set; } = 50;

        public static string HighScoreFile { get; set; } = "highscore.txt";
    }
}
