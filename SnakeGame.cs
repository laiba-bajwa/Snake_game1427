using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace llo
{
    public class SnakeGame
    {
        public enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        private readonly Random rnd = new Random();

        public List<Point> Snake { get; private set; } = new List<Point>();
        public Point Food { get; private set; } = Point.Empty;
        public Point BonusFood { get; private set; } = Point.Empty;

        public int Score { get; private set; } = 0;
        public int HighScore { get; private set; } = 0;

        public bool IsGameOver { get; private set; } = false;
        public bool IsPaused { get; private set; } = false;

        private Direction currentDirection = Direction.Right;
        private Direction nextDirection = Direction.Right;

        private int cols;
        private int rows;
        private int baseSpeedMs;

        public SnakeGame()
        {
            cols = GameSettings.Width;
            rows = GameSettings.Height;
            baseSpeedMs = GameSettings.BaseSpeed;
            LoadHighScore();
            Reset();
        }

        public void Reset()
        {
            Snake.Clear();
            int midX = cols / 2;
            int midY = rows / 2;
            Snake.Add(new Point(midX, midY));
            Snake.Add(new Point(midX - 1, midY));
            Snake.Add(new Point(midX - 2, midY));

            currentDirection = Direction.Right;
            nextDirection = Direction.Right;

            Score = 0;
            IsGameOver = false;
            IsPaused = false;

            PlaceFood();
            BonusFood = Point.Empty;
        }

        public void Update()
        {
            if (IsPaused || IsGameOver) return;

            if (!IsOpposite(nextDirection, currentDirection))
                currentDirection = nextDirection;

            Point head = Snake[0];
            Point newHead = head;
            switch (currentDirection)
            {
                case Direction.Up: newHead = new Point(head.X, head.Y - 1); break;
                case Direction.Down: newHead = new Point(head.X, head.Y + 1); break;
                case Direction.Left: newHead = new Point(head.X - 1, head.Y); break;
                case Direction.Right: newHead = new Point(head.X + 1, head.Y); break;
            }

            if (newHead.X < 0 || newHead.X >= cols || newHead.Y < 0 || newHead.Y >= rows)
            {
                OnGameOver();
                return;
            }

            if (Snake.Contains(newHead))
            {
                OnGameOver();
                return;
            }

            Snake.Insert(0, newHead);

            if (newHead == Food)
            {
                Score += GameSettings.FoodPoints;
                PlaceFood();
                if (rnd.Next(0, 4) == 0) PlaceBonusFood();
            }
            else if (BonusFood != Point.Empty && newHead == BonusFood)
            {
                Score += GameSettings.BonusPoints;
                BonusFood = Point.Empty;
            }
            else
            {
                Snake.RemoveAt(Snake.Count - 1);
            }
        }

        public void TogglePause() => IsPaused = !IsPaused;

        public void ChangeDirection(Direction dir)
        {
            if (!IsOpposite(dir, currentDirection))
                nextDirection = dir;
        }

        public int GetSpeed() => baseSpeedMs;

        private bool IsOpposite(Direction a, Direction b)
        {
            return (a == Direction.Up && b == Direction.Down)
                || (a == Direction.Down && b == Direction.Up)
                || (a == Direction.Left && b == Direction.Right)
                || (a == Direction.Right && b == Direction.Left);
        }

        private void PlaceFood()
        {
            while (true)
            {
                Point p = new Point(rnd.Next(0, cols), rnd.Next(0, rows));
                if (!Snake.Contains(p) && p != BonusFood)
                {
                    Food = p;
                    return;
                }
            }
        }

        private void PlaceBonusFood()
        {
            for (int i = 0; i < 200; i++)
            {
                Point p = new Point(rnd.Next(0, cols), rnd.Next(0, rows));
                if (!Snake.Contains(p) && p != Food)
                {
                    BonusFood = p;
                    return;
                }
            }
            BonusFood = Point.Empty;
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(GameSettings.HighScoreFile))
                {
                    var text = File.ReadAllText(GameSettings.HighScoreFile);
                    if (int.TryParse(text, out int v))
                        HighScore = v;
                }
            }
            catch { }
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(GameSettings.HighScoreFile, HighScore.ToString());
            }
            catch { }
        }

        private void OnGameOver()
        {
            if (Score > HighScore)
            {
                HighScore = Score;
                SaveHighScore();
            }
            IsGameOver = true;
        }
    }
}
