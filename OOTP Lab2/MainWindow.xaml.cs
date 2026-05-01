using System.Collections.ObjectModel;
using System.Windows;
using OOTP_Lab2.UI;
using System.Windows.Media;

namespace OOTP_Lab2
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<IShape> _shapes = new ObservableCollection<IShape>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateShapeCount();

            _shapes.CollectionChanged += (s, e) => UpdateShapeCount();

            
        }

        

        private void UpdateShapeCount()
        {
            ShapeCountText.Text = _shapes.Count.ToString();
        }

        private void RedrawCanvas()
        {
            DrawingCanvas.Children.Clear();
            foreach (var shape in _shapes)
            {
                ShapeRenderer.RenderShape(DrawingCanvas, shape);
            }
        }

        private void NewShapeButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreateShapeDialog();
            dialog.Owner = this;

            if (dialog.ShowDialog() == true && dialog.CreatedShape != null)
            {
                _shapes.Add(dialog.CreatedShape);
                RedrawCanvas();
                StatusText.Text = $"Added new {dialog.CreatedShape.ShapeType}";
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Clear all shapes?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _shapes.Clear();
                RedrawCanvas();
                StatusText.Text = "Canvas cleared";
            }
        }
    }
}