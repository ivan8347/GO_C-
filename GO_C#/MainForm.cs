using System;
using System.Drawing;
using System.Windows.Forms;

namespace GO_C_
{
    public class MainForm : Form
    {
        private int xPosition;
        private int yPosition;
        private int radius = 40;
        private int speed = 5;
        private Timer timer;

        public MainForm()
        {
            this.Width = 1200;
            this.Height = 600;
            this.Text = "Движущийся круг";

            // Начальная позиция
            xPosition = radius;
            yPosition = this.ClientSize.Height /4;

            // Создаем таймер
            timer = new Timer();
            timer.Interval = 30; // миллисекунды
            timer.Tick += Timer_Tick;
            timer.Start();

            // Обработчик перерисовки
            this.Paint += MainForm_Paint;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Обновляем позицию
            xPosition += speed;

            // Меняем направление при достижении границ
            if (xPosition + radius >= this.ClientSize.Width || xPosition - radius <= 0)
            {
                speed = -speed;
            }

            // Перерисовка формы
            this.Invalidate();
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            // Рисуем круг
            using (SolidBrush brush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(brush, xPosition - radius, yPosition - radius, radius * 2, radius * 2);
            }

            using (Pen pen = new Pen(Color.Yellow, 3))
            {
                g.DrawEllipse(pen, xPosition - radius, yPosition - radius, radius * 2, radius * 2);
            }
        }
    }
}