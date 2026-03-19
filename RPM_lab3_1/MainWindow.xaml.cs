using RPM_lab3_1.Fabric;
using RPM_lab3_1.Figure;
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

namespace RPM_lab3_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RedrawFigures();
        }


        private void cmbColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                RedrawFigures();
            }
        }

        private void btnRedraw_Click(object sender, RoutedEventArgs e)
        {
            RedrawFigures();
        }

        private void RedrawFigures()
        {
            if (cmbColor.SelectedItem is not ComboBoxItem item || item.Content == null)
                return;

            string colorName = item.Content.ToString();

            CircleCreator circleCreator = null;
            SquareCreator squareCreator = null;
            TriangleCreator triangleCreator = null;

            switch (colorName)
            {
                case "Красный":
                    circleCreator = new RedCircleCreator();
                    squareCreator = new RedSquareCreator();
                    triangleCreator = new RedTriangleCreator();
                    break;

                case "Синий":
                    circleCreator = new BlueCircleCreator();
                    squareCreator = new BlueSquareCreator();
                    triangleCreator = new BlueTriangleCreator();
                    break;

                case "Зелёный":
                    circleCreator = new GreenCircleCreator();
                    squareCreator = new GreenSquareCreator();
                    triangleCreator = new GreenTriangleCreator();
                    break;

                default:
                    return;
            }

            spShapes.Children.Clear();

            AddFigure(circleCreator?.CreateCircle());
            AddFigure(squareCreator?.CreateSquare());
            AddFigure(triangleCreator?.CreateTriangle());
        }

        private void AddFigure(Figuree figure)
        {
            if (figure == null) return;

            UIElement element = figure.CreateUIElement(70);
            spShapes.Children.Add(element);
        }

    }
}