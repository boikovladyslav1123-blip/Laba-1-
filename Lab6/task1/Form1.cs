using System;
using System.Drawing;
using System.Windows.Forms;

namespace task1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

    
            DrawParallelepiped(g, new Point(50, 50), 100, 50, 30);

   
            DrawFilledCircle(g, new Point(200, 150), 50);

  
            DrawRightTriangle(g, new Point(350, 50), 100, 50);


            DrawEllipse(g, new Rectangle(500, 50, 150, 80));


            DrawRectangle(g, new Rectangle(700, 50, 100, 50));
        }

        private void DrawParallelepiped(Graphics g, Point topLeft, int width, int height, int depth)
        {
            Point[] frontFace = {
                new Point(topLeft.X, topLeft.Y),
                new Point(topLeft.X + width, topLeft.Y),
                new Point(topLeft.X + width, topLeft.Y + height),
                new Point(topLeft.X, topLeft.Y + height)
            };

            Point[] topFace = {
                new Point(topLeft.X, topLeft.Y),
                new Point(topLeft.X + depth, topLeft.Y - depth),
                new Point(topLeft.X + width + depth, topLeft.Y - depth),
                new Point(topLeft.X + width, topLeft.Y)
            };

            Point[] sideFace = {
                new Point(topLeft.X + width, topLeft.Y),
                new Point(topLeft.X + width + depth, topLeft.Y - depth),
                new Point(topLeft.X + width + depth, topLeft.Y + height - depth),
                new Point(topLeft.X + width, topLeft.Y + height)
            };

            g.DrawPolygon(Pens.Black, frontFace);
            g.DrawPolygon(Pens.Black, topFace);
            g.DrawPolygon(Pens.Black, sideFace);

            g.FillPolygon(Brushes.LightGray, frontFace);
            g.FillPolygon(Brushes.DarkGray, topFace);
            g.FillPolygon(Brushes.Gray, sideFace);
        }

        private void DrawFilledCircle(Graphics g, Point center, int radius)
        {
            g.FillEllipse(Brushes.Blue, center.X - radius, center.Y - radius, radius * 2, radius * 2);
            g.DrawEllipse(Pens.Black, center.X - radius, center.Y - radius, radius * 2, radius * 2);
        }

        private void DrawRightTriangle(Graphics g, Point topLeft, int width, int height)
        {
            Point[] points = {
                new Point(topLeft.X, topLeft.Y),
                new Point(topLeft.X + width, topLeft.Y),
                new Point(topLeft.X, topLeft.Y + height)
            };

            g.FillPolygon(Brushes.Transparent, points);
            g.DrawPolygon(Pens.Black, points);
        }

        private void DrawEllipse(Graphics g, Rectangle bounds)
        {
            g.FillEllipse(Brushes.Transparent, bounds);
            g.DrawEllipse(Pens.Black, bounds);
        }

        private void DrawRectangle(Graphics g, Rectangle bounds)
        {
            g.FillRectangle(Brushes.Transparent, bounds);
            g.DrawRectangle(Pens.Black, bounds);
        }
    }
}