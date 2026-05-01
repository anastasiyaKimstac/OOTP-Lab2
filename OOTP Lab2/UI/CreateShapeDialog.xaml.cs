using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OOTP_Lab2.UI
{
    public partial class CreateShapeDialog : Window
    {
        private Dictionary<string, UIElement> _parameterInputs = new Dictionary<string, UIElement>();
        private IShapeFactory _selectedFactory;

        // Predefined colors for the editor - English names only
        private Dictionary<string, Brush> _availableBrushes = new Dictionary<string, Brush>
        {
            ["Black"] = Brushes.Black,
            ["Red"] = Brushes.Red,
            ["Blue"] = Brushes.Blue,
            ["Green"] = Brushes.Green,
            ["Yellow"] = Brushes.Yellow,
            ["Orange"] = Brushes.Orange,
            ["Purple"] = Brushes.Purple,
            ["Brown"] = Brushes.Brown,
            ["Light Blue"] = Brushes.LightBlue,
            ["Light Green"] = Brushes.LightGreen,
            ["Light Coral"] = Brushes.LightCoral,
            ["Lavender"] = Brushes.Lavender,
            ["Peach Puff"] = Brushes.PeachPuff,
            ["Light Pink"] = Brushes.LightPink,
            ["Gray"] = Brushes.Gray,
            ["White"] = Brushes.White,
            ["Transparent"] = Brushes.Transparent,
            ["Cyan"] = Brushes.Cyan,
            ["Magenta"] = Brushes.Magenta,
            ["Dark Blue"] = Brushes.DarkBlue,
            ["Dark Green"] = Brushes.DarkGreen,
            ["Dark Red"] = Brushes.DarkRed,
            ["Gold"] = Brushes.Gold,
            ["Silver"] = Brushes.Silver
        };

        public IShape CreatedShape { get; private set; }

        public CreateShapeDialog()
        {
            InitializeComponent();
            LoadShapeTypes();
        }

        private void LoadShapeTypes()
        {
            var shapeTypes = ShapeRegistry.GetAvailableShapeTypes();
            foreach (var shapeType in shapeTypes)
            {
                ShapeTypeCombo.Items.Add(shapeType);
            }

            if (ShapeTypeCombo.Items.Count > 0)
                ShapeTypeCombo.SelectedIndex = 0;
        }

        private void ShapeTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ShapeTypeCombo.SelectedItem == null) return;

            string shapeType = ShapeTypeCombo.SelectedItem.ToString();
            _selectedFactory = ShapeRegistry.GetFactory(shapeType);

            if (_selectedFactory != null)
            {
                BuildParameterUI(_selectedFactory.GetParameterTypes());
            }
        }

        private void BuildParameterUI(Dictionary<string, Type> parameters)
        {
            ParametersPanel.Children.Clear();
            _parameterInputs.Clear();

            // Use Grid for better layout with 2 columns
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            int paramCount = parameters.Count;
            int rows = (paramCount + 1) / 2;

            for (int i = 0; i < rows; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            int index = 0;
            foreach (var param in parameters)
            {
                int row = index / 2;
                int col = index % 2;

                // Create border for each parameter
                var border = new Border
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(5),
                    Padding = new Thickness(10, 8, 10, 8),
                    Background = new SolidColorBrush(Color.FromRgb(250, 250, 250))
                };

                var stackPanel = new StackPanel();

                // Create label for parameter
                var label = new TextBlock
                {
                    Text = param.Key + ":",
                    Margin = new Thickness(0, 0, 0, 5),
                    FontWeight = FontWeights.Bold,
                    FontSize = 12
                };
                stackPanel.Children.Add(label);

                // Create appropriate input control based on parameter type
                if (param.Value == typeof(Brush))
                {
                    // Brush selector - ComboBox with color names only (English text)
                    var comboBox = new ComboBox
                    {
                        Margin = new Thickness(0, 0, 0, 0),
                        Height = 30,
                        Tag = param.Key
                    };

                    // Add color options with simple text display (English names)
                    foreach (var brush in _availableBrushes)
                    {
                        var item = new ComboBoxItem
                        {
                            Content = brush.Key,  // Just the English text name
                            Tag = brush.Value
                        };
                        comboBox.Items.Add(item);
                    }

                    // Set default selection
                    if (param.Key == "Fill")
                        comboBox.SelectedIndex = GetDefaultFillIndex();
                    else if (param.Key == "Stroke")
                        comboBox.SelectedIndex = GetDefaultStrokeIndex();
                    else
                        comboBox.SelectedIndex = 0;

                    stackPanel.Children.Add(comboBox);
                    _parameterInputs[param.Key] = comboBox;
                }
                else if (param.Value == typeof(double))
                {
                    // Numeric input
                    var textBox = new TextBox
                    {
                        Height = 30,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        Text = GetDefaultValue(param.Key)
                    };
                    stackPanel.Children.Add(textBox);
                    _parameterInputs[param.Key] = textBox;
                }

                border.Child = stackPanel;
                Grid.SetRow(border, row);
                Grid.SetColumn(border, col);
                grid.Children.Add(border);

                index++;
            }

            ParametersPanel.Children.Add(grid);
        }

        private int GetDefaultFillIndex()
        {
            // Return index of default fill color (Light Blue)
            int index = 0;
            foreach (var brush in _availableBrushes)
            {
                if (brush.Key == "Light Blue")
                    return index;
                index++;
            }
            return 8; // Default fallback
        }

        private int GetDefaultStrokeIndex()
        {
            // Return index of default stroke color (Black)
            int index = 0;
            foreach (var brush in _availableBrushes)
            {
                if (brush.Key == "Black")
                    return index;
                index++;
            }
            return 0; // Default fallback
        }

        private string GetDefaultValue(string parameterName)
        {
            switch (parameterName)
            {
                case "X":
                case "Y":
                    return "100";
                case "Width":
                case "Height":
                    return "100";
                case "Radius":
                    return "50";
                case "X1":
                case "Y1":
                    return "50";
                case "X2":
                    return "200";
                case "Y2":
                    return "150";
                case "StrokeThickness":
                    return "2";
                default:
                    return "100";
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedFactory == null)
                {
                    MessageBox.Show("No shape type selected", "Error",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var parameters = new List<object>();
                var paramTypes = _selectedFactory.GetParameterTypes();

                foreach (var param in paramTypes)
                {
                    if (_parameterInputs.ContainsKey(param.Key))
                    {
                        var control = _parameterInputs[param.Key];

                        if (param.Value == typeof(Brush))
                        {
                            // Get selected brush from ComboBox
                            var comboBox = control as ComboBox;
                            if (comboBox != null && comboBox.SelectedItem != null)
                            {
                                var selectedItem = comboBox.SelectedItem as ComboBoxItem;
                                var brush = selectedItem?.Tag as Brush;
                                parameters.Add(brush ?? Brushes.Black);
                            }
                            else
                            {
                                // Default brush
                                parameters.Add(param.Key == "Fill" ? Brushes.LightBlue : Brushes.Black);
                            }
                        }
                        else if (param.Value == typeof(double))
                        {
                            // Get numeric value from TextBox
                            var textBox = control as TextBox;
                            double value = 100;
                            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
                            {
                                double.TryParse(textBox.Text, out value);
                            }
                            parameters.Add(value);
                        }
                    }
                    else
                    {
                        // Add default value if parameter missing
                        if (param.Value == typeof(Brush))
                            parameters.Add(param.Key == "Fill" ? Brushes.LightBlue : Brushes.Black);
                        else if (param.Value == typeof(double))
                            parameters.Add(100.0);
                    }
                }

                // Debug output
                System.Diagnostics.Debug.WriteLine($"Creating shape with {parameters.Count} parameters");
                for (int i = 0; i < parameters.Count; i++)
                {
                    System.Diagnostics.Debug.WriteLine($"Param {i}: {parameters[i]}");
                }

                CreatedShape = _selectedFactory.CreateShape(parameters.ToArray());

                if (CreatedShape != null)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to create shape", "Error",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating shape: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}