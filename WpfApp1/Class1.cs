using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace FiguresLibriary
{
    public abstract class Figures
    {
        public int X { get; set; }
        public int Y { get; set; }
        public abstract void Draw(Canvas canvas);
        public abstract void MoveTo(Canvas canvas, int delx, int dely);
    }

    public class Ellips : Figures
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public override void Draw(Canvas canvas)
        {
            System.Windows.Shapes.Ellipse ell = new System.Windows.Shapes.Ellipse();
            ell.Width = Width;
            ell.Height = Height;
            Canvas.SetLeft(ell, X);
            Canvas.SetTop(ell, Y);
            ell.Fill = Brushes.Black;
            canvas.Children.Add(ell);
        }
        public override void MoveTo(Canvas canvas, int delx, int dely)
        {
            
        }
    }

    public class Rectangle : Figures
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public override void Draw(Canvas canvas)
        {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Width = Width;
            rect.Height = Height;
            Canvas.SetLeft(rect, X);
            Canvas.SetTop(rect, Y);
            rect.Fill = Brushes.Black;
            canvas.Children.Add(rect);
        }
        public override void MoveTo(Canvas canvas, int delx, int dely)
        {

        }
    }

    public class Circle : Ellips
    {
        public int Side
        {
            get
            {
                return Width;
            }
            set
            {
                Width = value;
                Height = value;
            }
        }
    }

    public class Square : Rectangle
    {
        public int Side
        {
            get
            {
                return Width;
            }
            set
            {
                Width = value;
                Height = value;
            }
        }
    }
}
