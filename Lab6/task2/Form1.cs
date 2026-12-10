using System;
using System.Drawing;
using System.Windows.Forms;

namespace task2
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

            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;


            DrawHead(g, centerX, centerY - 100);


            DrawBody(g, centerX, centerY - 50);


            DrawArms(g, centerX, centerY - 50);


            DrawLegs(g, centerX, centerY + 50);
        }

        private void DrawHead(Graphics g, int centerX, int centerY)
        {

            g.FillEllipse(Brushes.PeachPuff, centerX - 25, centerY - 50, 50, 50);


            g.FillEllipse(Brushes.Black, centerX - 10, centerY - 35, 5, 5);
            g.FillEllipse(Brushes.Black, centerX + 5, centerY - 35, 5, 5);


            g.DrawArc(Pens.Black, centerX - 10, centerY - 25, 20, 10, 0, -180);
        }

        private void DrawBody(Graphics g, int centerX, int centerY)
        {

            g.DrawLine(Pens.Black, centerX, centerY, centerX, centerY + 100);
        }

        private void DrawArms(Graphics g, int centerX, int centerY)
        {

            g.DrawLine(Pens.Black, centerX, centerY, centerX - 50, centerY + 50);

            g.DrawLine(Pens.Black, centerX, centerY, centerX + 50, centerY + 50);
        }

        private void DrawLegs(Graphics g, int centerX, int centerY)
        {

            g.DrawLine(Pens.Black, centerX, centerY, centerX - 30, centerY + 100);

            g.DrawLine(Pens.Black, centerX, centerY, centerX + 30, centerY + 100);
        }
    }
}