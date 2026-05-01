using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using OOTP_Lab2.Shapes;

namespace OOTP_Lab2.UI
{
    // Separated rendering logic - shapes don't know how to draw themselves
    public static class ShapeRenderer
    {
        public static void RenderShape(Canvas canvas, IShape shape)
        {
            if (shape == null) return;

            // Type-based rendering (this is acceptable because rendering is separate from shape logic)
            switch (shape)
            {
                case RectangleShape rect:
                    DrawRectangle(canvas, rect);
                    break;
                case EllipseShape ellipse:
                    DrawEllipse(canvas, ellipse);
                    break;
                case CircleShape circle:
                    DrawCircle(canvas, circle);
                    break;
                case LineShape line:
                    DrawLine(canvas, line);
                    break;
                case TriangleShape triangle:
                    DrawTriangle(canvas, triangle);
                    break;
            }
        }

        private static void DrawRectangle(Canvas canvas, RectangleShape rect)
        {
            var element = new System.Windows.Shapes.Rectangle
            {
                Width = rect.Width,
                Height = rect.Height,
                Fill = rect.Fill,           
                Stroke = rect.Stroke,      
                StrokeThickness = rect.StrokeThickness
            };
            Canvas.SetLeft(element, rect.X);
            Canvas.SetTop(element, rect.Y);
            canvas.Children.Add(element);
        }

        private static void DrawEllipse(Canvas canvas, EllipseShape ellipse)
        {
            var element = new System.Windows.Shapes.Ellipse
            {
                Width = ellipse.Width,
                Height = ellipse.Height,
                Fill = ellipse.Fill,
                Stroke = ellipse.Stroke,
                StrokeThickness = ellipse.StrokeThickness
            };
            Canvas.SetLeft(element, ellipse.X);
            Canvas.SetTop(element, ellipse.Y);
            canvas.Children.Add(element);
        }

        private static void DrawCircle(Canvas canvas, CircleShape circle)
        {
            var element = new System.Windows.Shapes.Ellipse
            {
                Width = circle.Radius * 2,
                Height = circle.Radius * 2,
                Fill = circle.Fill,
                Stroke = circle.Stroke,
                StrokeThickness = circle.StrokeThickness
            };
            Canvas.SetLeft(element, circle.X - circle.Radius);
            Canvas.SetTop(element, circle.Y - circle.Radius);
            canvas.Children.Add(element);
        }

        private static void DrawLine(Canvas canvas, LineShape line)
        {
            var element = new System.Windows.Shapes.Line
            {
                X1 = line.X1,
                Y1 = line.Y1,
                X2 = line.X2,
                Y2 = line.Y2,
                Stroke = line.Stroke,
                StrokeThickness = line.StrokeThickness
            };
            canvas.Children.Add(element);
        }

        private static void DrawTriangle(Canvas canvas, TriangleShape triangle)
        {
            var points = triangle.GetPoints();
            var element = new Polygon
            {
                Points = new PointCollection(points),
                Fill = triangle.Fill,
                Stroke = triangle.Stroke,
                StrokeThickness = triangle.StrokeThickness
            };
            canvas.Children.Add(element);
        }
    }
}