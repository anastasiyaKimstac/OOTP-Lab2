using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace OOTP_Lab2.Shapes
{
    public class TriangleShape : ShapeBase
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public override string ShapeType => "Triangle";

        public TriangleShape(Brush fill, Brush stroke, double strokeThickness,
                             double x, double y, double width, double height)
            : base(fill, stroke, strokeThickness)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public Point[] GetPoints()
        {
            return new Point[]
            {
                new Point(X + Width / 2, Y),
                new Point(X, Y + Height),
                new Point(X + Width, Y + Height)
            };
        }

        public override Dictionary<string, object> GetProperties()
        {
            return new Dictionary<string, object>
            {
                ["X"] = X,
                ["Y"] = Y,
                ["Width"] = Width,
                ["Height"] = Height,
                ["Fill"] = Fill,
                ["Stroke"] = Stroke,
                ["StrokeThickness"] = StrokeThickness
            };
        }

        public override void SetProperty(string name, object value)
        {
            switch (name)
            {
                case "X": X = Convert.ToDouble(value); break;
                case "Y": Y = Convert.ToDouble(value); break;
                case "Width": Width = Convert.ToDouble(value); break;
                case "Height": Height = Convert.ToDouble(value); break;
                case "Fill": Fill = value as Brush; break;
                case "Stroke": Stroke = value as Brush; break;
                case "StrokeThickness": StrokeThickness = Convert.ToDouble(value); break;
            }
        }
    }
}