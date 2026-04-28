using FiguresLibriary;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EllBut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Ellips ell = new Ellips();
                ell.X = Convert.ToInt32(XCoord.Text);
                ell.Y = Convert.ToInt32(YCoord.Text);
                ell.Width = Convert.ToInt32(Width.Text);
                ell.Height = Convert.ToInt32(Height.Text);

                if (!IsWithinBounds(ell.X, ell.Y, ell.Width, ell.Height))
                {
                    MessageBox.Show("Фигура выходит за границы Canvas!");
                    return;
                }

                ell.Draw(MyPict);
            }
            catch
            {

            }
        }

        private void RectBut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FiguresLibriary.Rectangle rect = new FiguresLibriary.Rectangle();
                rect.X = Convert.ToInt32(XCoord.Text);
                rect.Y = Convert.ToInt32(YCoord.Text);
                rect.Width = Convert.ToInt32(Width.Text);
                rect.Height = Convert.ToInt32(Height.Text);

                if (!IsWithinBounds(rect.X, rect.Y, rect.Width, rect.Height))
                {
                    MessageBox.Show("Фигура выходит за границы Canvas!");
                    return;
                }

                rect.Draw(MyPict);
            }
            catch
            {
            
            }
        }

        private void CircleBut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FiguresLibriary.Circle circle = new FiguresLibriary.Circle();
                circle.X = Convert.ToInt32(XCoord.Text);
                circle.Y = Convert.ToInt32(YCoord.Text);
                circle.Side = Convert.ToInt32(Width.Text);

                if (!IsWithinBounds(circle.X, circle.Y, circle.Side, circle.Side))
                {
                    MessageBox.Show("Фигура выходит за границы Canvas!");
                    return;
                }

                circle.Draw(MyPict);
            }
            catch
            {

            }
        }

        private void SquareBut_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FiguresLibriary.Square square = new FiguresLibriary.Square();
                square.X = Convert.ToInt32(XCoord.Text);
                square.Y = Convert.ToInt32(YCoord.Text);
                square.Side = Convert.ToInt32(Width.Text);

                if (!IsWithinBounds(square.X, square.Y, square.Side, square.Side))
                {
                    MessageBox.Show("Фигура выходит за границы Canvas!");
                    return;
                }

                square.Draw(MyPict);
            }
            catch
            {

            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            MyPict.Children.Clear();
        }

        private void Pol_Click(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1();
            window1.Show();
            this.Close();
        }

        private UIElement GetLastFigure()
        {
            if (MyPict.Children.Count == 0) return null;
            return MyPict.Children[MyPict.Children.Count - 1];
        }

        private double GetFigureWidth(UIElement figure)
        {
            if (figure is FrameworkElement element)
                return element.Width;
            return 50;
        }

        private double GetFigureHeight(UIElement figure)
        {
            if (figure is FrameworkElement element)
                return element.Height;
            return 50;
        }

        private bool CanMove(double newLeft, double newTop, UIElement figure)
        {
            double width = GetFigureWidth(figure);
            double height = GetFigureHeight(figure);

            double minLeft = 0;
            double minTop = 0;
            double maxLeft = MyPict.ActualWidth - width;
            double maxTop = MyPict.ActualHeight - height;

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

        private bool IsWithinBounds(double x, double y, double width, double height)
        {
            if (x < 0) return false;
            if (y < 0) return false;
            if (x + width > MyPict.ActualWidth) return false;
            if (y + height > MyPict.ActualHeight) return false;
            return true;
        }

        private void Scale_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var figure = GetLastFigure();
                if (figure == null)
                {
                    MessageBox.Show("Нет фигур для масштабирования");
                    return;
                }

                if (!double.TryParse(Scaler.Text, out double multiplier))
                {
                    MessageBox.Show("Введите корректное число в поле множителя");
                    return;
                }

                if (multiplier <= 0)
                {
                    MessageBox.Show("Множитель должен быть больше 0");
                    return;
                }

                double left = Canvas.GetLeft(figure);
                double top = Canvas.GetTop(figure);
                if (double.IsNaN(left)) left = 0;
                if (double.IsNaN(top)) top = 0;

                double oldWidth = GetFigureWidth(figure);
                double oldHeight = GetFigureHeight(figure);

                double newWidth = oldWidth * multiplier;
                double newHeight = oldHeight * multiplier;

                if (!IsWithinBounds(left, top, newWidth, newHeight))
                {
                    MessageBox.Show("Фигура в новых размерах выходит за границы Canvas!");
                    return;
                }

                if (figure is System.Windows.Shapes.Ellipse ellipse)
                {
                    ellipse.Width = newWidth;
                    ellipse.Height = newHeight;
                }
                else if (figure is System.Windows.Shapes.Rectangle rect)
                {
                    rect.Width = newWidth;
                    rect.Height = newHeight;
                }

                Canvas.SetLeft(figure, left);
                Canvas.SetTop(figure, top);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}