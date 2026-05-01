using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace OOTP_Lab2.Shapes
{
    public class LineShape : ShapeBase
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }

        public override string ShapeType => "Line";

        public LineShape(Brush stroke, double strokeThickness,
                         double x1, double y1, double x2, double y2)
            : base(null, stroke, strokeThickness)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        public override Dictionary<string, object> GetProperties()
        {
            return new Dictionary<string, object>
            {
                ["X1"] = X1,
                ["Y1"] = Y1,
                ["X2"] = X2,
                ["Y2"] = Y2,
                ["Stroke"] = Stroke,
                ["StrokeThickness"] = StrokeThickness
            };
        }

        public override void SetProperty(string name, object value)
        {
            switch (name)
            {
                case "X1": X1 = Convert.ToDouble(value); break;
                case "Y1": Y1 = Convert.ToDouble(value); break;
                case "X2": X2 = Convert.ToDouble(value); break;
                case "Y2": Y2 = Convert.ToDouble(value); break;
                case "Stroke": Stroke = value as Brush; break;
                case "StrokeThickness": StrokeThickness = Convert.ToDouble(value); break;
            }
        }
    }
}