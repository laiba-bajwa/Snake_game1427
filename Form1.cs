using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace llo
{
    public partial class Form1 : Form
    {
        private SnakeGame game;
        private bool gameStarted = false;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
            lblGameOver.Visible = false;
            panel1.Visible = true;
        }

        private void InitializeGame()
        {
            game = new SnakeGame();
            UpdateScoreDisplay();
            gameTimer.Interval = game.GetSpeed();
        }

        private void UpdateScoreDisplay()
        {
            lblScoreValue.Text = game.Score.ToString();
            lblHighScoreValue.Text = game.HighScore.ToString();
        }

        private void DrawGrid(Graphics g)
        {
            Pen gridPen = new Pen(GameSettings.GridColor, 1);

            // Draw vertical lines
            for (int x = 0; x <= GameSettings.Width; x++)
            {
                g.DrawLine(gridPen,
                    x * GameSettings.CellSize,
                0,
                    x * GameSettings.CellSize,
                    GameSettings.Height * GameSettings.CellSize);
            }

            // Draw horizontal lines
            for (int y = 0; y <= GameSettings.Height; y++)
            {
                g.DrawLine(gridPen,
                0,
                    y * GameSettings.CellSize,
                GameSettings.Width * GameSettings.CellSize,
                    y * GameSettings.CellSize);
            }
        }

        private void DrawSnake(Graphics g)
        {
            if (game.Snake == null) return;

            // Draw snake body
            Brush snakeBrush = new SolidBrush(GameSettings.SnakeColor);
            for (int i = 0; i < game.Snake.Count; i++)
            {
                Point segment = game.Snake[i];

                // Head is different color
                if (i == 0)
                {
                    snakeBrush = new SolidBrush(GameSettings.HeadColor);
                }
                else
                {
                    snakeBrush = new SolidBrush(GameSettings.SnakeColor);
                }

                g.FillRectangle(snakeBrush,
                    segment.X * GameSettings.CellSize + 1,
                    segment.Y * GameSettings.CellSize + 1,
                    GameSettings.CellSize - 2,
                    GameSettings.CellSize - 2);
            }
        }

        private void DrawFood(Graphics g)
        {
            Brush foodBrush = new SolidBrush(GameSettings.FoodColor);
            g.FillEllipse(foodBrush,
                game.Food.X * GameSettings.CellSize + 2,
                game.Food.Y * GameSettings.CellSize + 2,
                GameSettings.CellSize - 4,
                GameSettings.CellSize - 4);
        }

        private void GameArea_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Clear background
            g.Clear(GameSettings.BackgroundColor);

            // Draw grid
            DrawGrid(g);

            // Draw food
            DrawFood(g);

            // Draw snake
            DrawSnake(g);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameStarted || game.IsGameOver) return;

            game.Update();
            UpdateScoreDisplay();

            if (game.IsGameOver)
            {
                gameTimer.Stop();
                lblGameOver.Visible = true;
                panel1.Visible = true;
                btnStart.Text = "Restart Game";
                gameStarted = false;
            }

            gameArea.Invalidate();
            gameTimer.Interval = game.GetSpeed();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!gameStarted || game.IsPaused) return;

            switch (e.KeyCode)
            {
                case Keys.Up:
                    game.ChangeDirection(SnakeGame.Direction.Up);
                    break;
                case Keys.Down:
                    game.ChangeDirection(SnakeGame.Direction.Down);
                    break;
                case Keys.Left:
                    game.ChangeDirection(SnakeGame.Direction.Left);
                    break;
                case Keys.Right:
                    game.ChangeDirection(SnakeGame.Direction.Right);
                    break;
                case Keys.Space:
                    TogglePause();
                    break;
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (game.IsGameOver || !gameStarted)
            {
                // Start new game
                InitializeGame();
                gameStarted = true;
                lblGameOver.Visible = false;
                panel1.Visible = false;
                btnStart.Text = "Restart Game";
                gameTimer.Start();
            }
            else
            {
                // Restart game
                InitializeGame();
                gameStarted = true;
                lblGameOver.Visible = false;
                panel1.Visible = false;
                gameTimer.Start();
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            TogglePause();
        }

        private void TogglePause()
        {
            if (!gameStarted) return;

            game.TogglePause();

            if (game.IsPaused)
            {
                gameTimer.Stop();
                btnPause.Text = "Resume";
                lblInstructions.Text = "GAME PAUSED\n\nPress Resume to continue";
                panel1.Visible = true;
            }
            else
            {
                gameTimer.Start();
                btnPause.Text = "Pause";
                panel1.Visible = false;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
        private void GreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.SnakeColor = Color.LimeGreen;
            GameSettings.HeadColor = Color.Green;
            gameArea.Invalidate();
        }

        private void BlueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.SnakeColor = Color.DeepSkyBlue;
            GameSettings.HeadColor = Color.Blue;
            gameArea.Invalidate();
        }

        private void RedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.SnakeColor = Color.OrangeRed;
            GameSettings.HeadColor = Color.Red;
            gameArea.Invalidate();
        }

        private void greenToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ClearColorTicks();
            greenToolStripMenuItem.Checked = true;

            GameSettings.SnakeColor = Color.LimeGreen;
            GameSettings.HeadColor = Color.Green;
            gameArea.Invalidate();


        }

        private void blueToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ClearColorTicks();
            blueToolStripMenuItem.Checked = true;

            GameSettings.SnakeColor = Color.DeepSkyBlue;
            GameSettings.HeadColor = Color.Blue;
            gameArea.Invalidate();


        }

        private void redToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            ClearColorTicks();
            redToolStripMenuItem.Checked = true;

            GameSettings.SnakeColor = Color.OrangeRed;
            GameSettings.HeadColor = Color.Red;
            gameArea.Invalidate();


        }
        private void SlowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.BaseSpeed = GameSettings.LowSpeed;
            gameTimer.Interval = GameSettings.BaseSpeed;
        }

        private void MediumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.BaseSpeed = 120;
            gameTimer.Interval = GameSettings.BaseSpeed;
        }

        private void FastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GameSettings.BaseSpeed = GameSettings.FastSpeed;
            gameTimer.Interval = GameSettings.BaseSpeed;
        }

        private void slowToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.slowToolStripMenuItem.Click += SlowToolStripMenuItem_Click;
      

        }

        private void mediumToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            
            this.mediumToolStripMenuItem.Click += MediumToolStripMenuItem_Click;
         

        }

        private void fastToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
           
            this.fastToolStripMenuItem.Click += FastToolStripMenuItem_Click;

        }
        private void ClearColorTicks()
        {
            greenToolStripMenuItem.Checked = false;
            blueToolStripMenuItem.Checked = false;
            redToolStripMenuItem.Checked = false;
        }

        //private void btnPlay_Click(object sender, EventArgs e)
        //{
        //    startPanel.Visible = false;   // start screen hide
        //    panel1.Visible = false;       // instructions panel hide (tumhara)
        //    lblGameOver.Visible = false;

        //    InitializeGame();
        //    gameStarted = true;
        //    gameTimer.Start();
        //}

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}