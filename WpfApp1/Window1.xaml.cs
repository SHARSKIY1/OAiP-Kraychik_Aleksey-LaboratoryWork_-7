using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private Point[] Points;
        private int currentPoint = 0;
        private int totalPoints = 0;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                totalPoints = Convert.ToInt32(PointNum.Text);

                if (totalPoints <= 0)
                {
                    MessageBox.Show("Введите целое положительное число");
                    return;
                }

                Points = new Point[totalPoints];
                currentPoint = 0;

                TextXcoord.Visibility = Visibility.Visible;
                Xcoord.Visibility = Visibility.Visible;
                TextYcoord.Visibility = Visibility.Visible;
                Ycoord.Visibility = Visibility.Visible;

                Accept.Visibility = Visibility.Collapsed;
                Next.Visibility = Visibility.Visible;

                TextXcoord.Text = $"Введите X {currentPoint + 1} точки";
                TextYcoord.Text = $"Введите Y {currentPoint + 1} точки";
                Xcoord.Clear();
                Ycoord.Clear();
            }
            catch
            {

            }
        }

        private void Button_NextPoint(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Xcoord.Text) ||
                string.IsNullOrWhiteSpace(Ycoord.Text))
            {
                MessageBox.Show("Введите координаты");
                return;
            }

            double x = Convert.ToDouble(Xcoord.Text);
            double y = Convert.ToDouble(Ycoord.Text);

            Points[currentPoint] = new Point(x, y);

            currentPoint++;

            if (currentPoint < totalPoints)
            {
                TextXcoord.Text = $"Введите X {currentPoint + 1} точки";
                TextYcoord.Text = $"Введите Y {currentPoint + 1} точки";
                Xcoord.Clear();
                Ycoord.Clear();
            }
            else
            {
                DrawPolygon();

                TextXcoord.Visibility = Visibility.Collapsed;
                Xcoord.Visibility = Visibility.Collapsed;
                TextYcoord.Visibility = Visibility.Collapsed;
                Ycoord.Visibility = Visibility.Collapsed;
                Next.Visibility = Visibility.Collapsed;
                Accept.Visibility = Visibility.Visible;

                PointNum.Clear();
                Xcoord.Clear();
                Ycoord.Clear();
                TextXcoord.Text = "Введите X 1 точки";
                TextYcoord.Text = "Введите Y 1 точки";
            }
        }

        public void DrawPolygon()
        {
            Drawing.Children.Clear();

            if (Points.Length < 3) return;

            double minX = Points.Min(p => p.X);
            double minY = Points.Min(p => p.Y);
            double maxX = Points.Max(p => p.X);
            double maxY = Points.Max(p => p.Y);

            double polygonWidth = maxX - minX;
            double polygonHeight = maxY - minY;

            if (Drawing.ActualWidth > 0 && Drawing.ActualHeight > 0)
            {
                if (polygonWidth > Drawing.ActualWidth || polygonHeight > Drawing.ActualHeight)
                {
                    MessageBox.Show("Фигура не влезает в окно! Уменьшите координаты точек.",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            Polygon polygon = new Polygon();

            PointCollection points = new PointCollection();
            for (int i = 0; i < Points.Length; i++)
            {
                points.Add(new Point(Points[i].X - minX, Points[i].Y - minY));
            }

            polygon.Points = points;
            polygon.Fill = Brushes.Blue;

            Canvas.SetLeft(polygon, minX);
            Canvas.SetTop(polygon, minY);

            Drawing.Children.Add(polygon);
        }

        private UIElement GetLastFigure()
        {
            if (Drawing.Children.Count == 0) return null;
            return Drawing.Children[Drawing.Children.Count - 1];
        }

        private double GetFigureWidth(UIElement figure)
        {
            if (figure is Polygon polygon && polygon.Points.Count > 0)
            {
                double minX = polygon.Points.Min(p => p.X);
                double maxX = polygon.Points.Max(p => p.X);
                return maxX - minX;
            }
            return 50;
        }

        private double GetFigureHeight(UIElement figure)
        {
            if (figure is Polygon polygon && polygon.Points.Count > 0)
            {
                double minY = polygon.Points.Min(p => p.Y);
                double maxY = polygon.Points.Max(p => p.Y);
                return maxY - minY;
            }
            return 50;
        }

        private bool CanMove(double newLeft, double newTop, UIElement figure)
        {
            double width = GetFigureWidth(figure);
            double height = GetFigureHeight(figure);

            double minLeft = 0;
            double minTop = 0;
            double maxLeft = Drawing.ActualWidth - width;
            double maxTop = Drawing.ActualHeight - height;

            if (maxLeft < 0) return true;
            if (maxTop < 0) return true;

            if (newLeft < minLeft) return false;
            if (newTop < minTop) return false;
            if (newLeft > maxLeft) return false;
            if (newTop > maxTop) return false;

            return true;
        }

        private void Up_Click(object sender, RoutedEventArgs e)
        {
            var figure = GetLastFigure();
            if (figure == null) return;

            double left = Canvas.GetLeft(figure);
            double top = Canvas.GetTop(figure);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            double newTop = top - 10;

            if (CanMove(left, newTop, figure))
            {
                Canvas.SetTop(figure, newTop);
            }
        }

        private void Down_Click(object sender, RoutedEventArgs e)
        {
            var figure = GetLastFigure();
            if (figure == null) return;

            double left = Canvas.GetLeft(figure);
            double top = Canvas.GetTop(figure);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            double newTop = top + 10;

            if (CanMove(left, newTop, figure))
            {
                Canvas.SetTop(figure, newTop);
            }
        }

        private void Left_Click(object sender, RoutedEventArgs e)
        {
            var figure = GetLastFigure();
            if (figure == null) return;

            double left = Canvas.GetLeft(figure);
            double top = Canvas.GetTop(figure);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            double newLeft = left - 10;

            if (CanMove(newLeft, top, figure))
            {
                Canvas.SetLeft(figure, newLeft);
            }
        }

        private void Right_Click(object sender, RoutedEventArgs e)
        {
            var figure = GetLastFigure();
            if (figure == null) return;

            double left = Canvas.GetLeft(figure);
            double top = Canvas.GetTop(figure);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            double newLeft = left + 10;

            if (CanMove(newLeft, top, figure))
            {
                Canvas.SetLeft(figure, newLeft);
            }
        }
    }
}
