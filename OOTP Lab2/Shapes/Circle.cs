using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace OOTP_Lab2.Shapes
{
    public class CircleShape : ShapeBase
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Radius { get; set; }

        public override string ShapeType => "Circle";

        public CircleShape(Brush fill, Brush stroke, double strokeThickness,
                           double x, double y, double radius)
            : base(fill, stroke, strokeThickness)
        {
            X = x;
            Y = y;
            Radius = radius;
        }

        public override Dictionary<string, object> GetProperties()
        {
            return new Dictionary<string, object>
            {
                ["X"] = X,
                ["Y"] = Y,
                ["Radius"] = Radius,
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
                case "Radius": Radius = Convert.ToDouble(value); break;
                case "Fill": Fill = value as Brush; break;
                case "Stroke": Stroke = value as Brush; break;
                case "StrokeThickness": StrokeThickness = Convert.ToDouble(value); break;
            }
        }
    }
}