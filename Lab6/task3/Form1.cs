using System;
using System.Drawing;
using System.Windows.Forms;

namespace task3
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private float[] angles;
        private float[] angularSpeeds;
        private int[] phaseOffsets;
        private Color[] colors;
        private int numCircles = 5;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            angles = new float[numCircles];
            angularSpeeds = new float[numCircles];
            phaseOffsets = new int[numCircles];
            colors = new Color[numCircles];
            Random rand = new Random();

            for (int i = 0; i < numCircles; i++)
            {
                angles[i] = 0;
                angularSpeeds[i] = (float)(rand.NextDouble() * 5 + 1); 
                phaseOffsets[i] = rand.Next(360); 
                colors[i] = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256)); 
            }

            timer = new System.Windows.Forms.Timer
            {
                Interval = 50 
            };
            timer.Tick += TimerTick;
            timer.Start();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void TimerTick(object sender, EventArgs e)
        {
            for (int i = 0; i < numCircles; i++)
            {
                angles[i] = (angles[i] + angularSpeeds[i]) % 360;
            }
            this.Invalidate(); 
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            int radius = 50;
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            for (int i = 0; i < numCircles; i++)
            {
                DrawRotatingCircle(g, centerX, centerY, radius, angles[i], phaseOffsets[i], colors[i]);
            }
        }

        private void DrawRotatingCircle(Graphics g, int centerX, int centerY, int radius, float angle, int phaseOffset, Color color)
        {
            float angleRad = (angle + phaseOffset) * (float)Math.PI / 180;
            int x = centerX + (int)(Math.Cos(angleRad) * radius);
            int y = centerY + (int)(Math.Sin(angleRad) * radius);
            Brush brush = new SolidBrush(color);
            g.FillEllipse(brush, x - 20, y - 20, 40, 40);
        }
    }
}