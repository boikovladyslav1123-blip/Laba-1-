using System;
using System.Drawing;
using System.Windows.Forms;

namespace task4
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private int rocketY;
        private int flameColorIndex;
        private Color[] flameColors = { Color.Red, Color.Orange, Color.Yellow };

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            rocketY = this.ClientSize.Height - 150; 

            timer = new System.Windows.Forms.Timer
            {
                Interval = 100 
            };
            timer.Tick += TimerTick;
            timer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void TimerTick(object sender, EventArgs e)
        {
            flameColorIndex = (flameColorIndex + 1) % flameColors.Length;
            rocketY -= 5;
            if (rocketY + 100 < 0) 
            {
                timer.Stop();
            }
            this.Invalidate(); 
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            DrawRocket(g, new Point(this.ClientSize.Width / 2, rocketY));

            DrawFlame(g, new Point(this.ClientSize.Width / 2, rocketY + 100), flameColors[flameColorIndex]);
        }

        private void DrawRocket(Graphics g, Point position)
        {
            g.FillRectangle(Brushes.Gray, position.X - 15, position.Y, 30, 100);

            Point[] nose =
            {
                new Point(position.X - 15, position.Y),
                new Point(position.X + 15, position.Y),
                new Point(position.X, position.Y - 30)
            };
            g.FillPolygon(Brushes.DarkGray, nose);

            Point[] leftWing =
            {
                new Point(position.X - 15, position.Y + 40),
                new Point(position.X - 35, position.Y + 70),
                new Point(position.X - 15, position.Y + 70)
            };
            g.FillPolygon(Brushes.DarkGray, leftWing);

            Point[] rightWing =
            {
                new Point(position.X + 15, position.Y + 40),
                new Point(position.X + 35, position.Y + 70),
                new Point(position.X + 15, position.Y + 70)
            };
            g.FillPolygon(Brushes.DarkGray, rightWing);

            g.FillRectangle(Brushes.Red, position.X - 15, position.Y + 20, 30, 10);
            g.FillRectangle(Brushes.Red, position.X - 15, position.Y + 50, 30, 10);
        }

        private void DrawFlame(Graphics g, Point position, Color color)
        {
            Brush flameBrush = new SolidBrush(color);
            Point[] flame =
            {
                new Point(position.X - 15, position.Y),
                new Point(position.X + 15, position.Y),
                new Point(position.X, position.Y + 40)
            };
            g.FillPolygon(flameBrush, flame);

            flameBrush = new SolidBrush(Color.FromArgb(128, color)); 
            Point[] innerFlame =
            {
                new Point(position.X - 10, position.Y),
                new Point(position.X + 10, position.Y),
                new Point(position.X, position.Y + 30)
            };
            g.FillPolygon(flameBrush, innerFlame);
        }
    }
}
