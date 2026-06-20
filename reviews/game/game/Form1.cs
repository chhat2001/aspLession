using System;
using System.Drawing;
using System.Windows.Forms;

namespace game
{
    public partial class Form1 : Form
    {
        int playerX = 100;
        int playerY = 400;

        int enemyX = 500;
        int enemyY = 100;

        int bulletX = -100;
        int bulletY = -100;

        bool shoot = false;

        Timer gameTimer = new Timer();

        public Form1()
        {
            InitializeComponent();

            this.Width = 800;
            this.Height = 600;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;

            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;

            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            // Bullet move
            if (shoot)
            {
                bulletY -= 15;
            }

            // Hit enemy
            Rectangle bullet = new Rectangle(bulletX, bulletY, 10, 20);
            Rectangle enemy = new Rectangle(enemyX, enemyY, 60, 60);

            if (bullet.IntersectsWith(enemy))
            {
                enemyX = new Random().Next(50, 700);
                enemyY = 50;

                shoot = false;
                bulletX = -100;
                bulletY = -100;
            }

            // Reset bullet
            if (bulletY < 0)
            {
                shoot = false;
            }

            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Player
            g.FillRectangle(Brushes.Blue, playerX, playerY, 60, 60);

            // Enemy
            g.FillRectangle(Brushes.Red, enemyX, enemyY, 60, 60);

            // Bullet
            g.FillRectangle(Brushes.Yellow, bulletX, bulletY, 10, 20);

            // Text
            g.DrawString("Battle Game",
                new Font("Arial", 20),
                Brushes.White,
                10,
                10);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Move
            if (e.KeyCode == Keys.Left)
            {
                playerX -= 10;
            }

            if (e.KeyCode == Keys.Right)
            {
                playerX += 10;
            }

            // Shoot
            if (e.KeyCode == Keys.Space && !shoot)
            {
                shoot = true;

                bulletX = playerX + 25;
                bulletY = playerY;
            }
        }
    }
}