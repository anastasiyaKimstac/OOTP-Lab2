using System;
using System.Collections.Generic;
using System.Windows.Media;
using OOTP_Lab2.Shapes;

namespace OOTP_Lab2
{
    // Factory interface - each shape type provides its own factory
    public interface IShapeFactory
    {
        string ShapeType { get; }
        IShape CreateShape(params object[] parameters);
        Dictionary<string, Type> GetParameterTypes();
    }

    // Factory for Rectangle shapes
    public class RectangleFactory : IShapeFactory
    {
        public string ShapeType => "Rectangle";

        public IShape CreateShape(params object[] parameters)
        {
            return new RectangleShape(
                (Brush)parameters[0],
                (Brush)parameters[1],
                (double)parameters[2],
                (double)parameters[3],
                (double)parameters[4],
                (double)parameters[5],
                (double)parameters[6]
            );
        }

        public Dictionary<string, Type> GetParameterTypes()
        {
            return new Dictionary<string, Type>
            {
                ["Fill"] = typeof(Brush),
                ["Stroke"] = typeof(Brush),
                ["StrokeThickness"] = typeof(double),
                ["X"] = typeof(double),
                ["Y"] = typeof(double),
                ["Width"] = typeof(double),
                ["Height"] = typeof(double)
            };
        }
    }

    // Factory for Ellipse shapes
    public class EllipseFactory : IShapeFactory
    {
        public string ShapeType => "Ellipse";

        public IShape CreateShape(params object[] parameters)
        {
            return new EllipseShape(
                (Brush)parameters[0],
                (Brush)parameters[1],
                (double)parameters[2],
                (double)parameters[3],
                (double)parameters[4],
                (double)parameters[5],
                (double)parameters[6]
            );
        }

        public Dictionary<string, Type> GetParameterTypes()
        {
            return new Dictionary<string, Type>
            {
                ["Fill"] = typeof(Brush),
                ["Stroke"] = typeof(Brush),
                ["StrokeThickness"] = typeof(double),
                ["X"] = typeof(double),
                ["Y"] = typeof(double),
                ["Width"] = typeof(double),
                ["Height"] = typeof(double)
            };
        }
    }

    // Factory for Circle shapes
    public class CircleFactory : IShapeFactory
    {
        public string ShapeType => "Circle";

        public IShape CreateShape(params object[] parameters)
        {
            return new RectangleShape(
                (Brush)parameters[0],  // Fill
                (Brush)parameters[1],  // Stroke
                (double)parameters[2], // StrokeThickness
                (double)parameters[3], // X
                (double)parameters[4], // Y
                (double)parameters[5], // Width
                (double)parameters[6]  // Height
            );
        }
        public Dictionary<string, Type> GetParameterTypes()
        {
            return new Dictionary<string, Type>
            {
                ["Fill"] = typeof(Brush),
                ["Stroke"] = typeof(Brush),
                ["StrokeThickness"] = typeof(double),
                ["X"] = typeof(double),
                ["Y"] = typeof(double),
                ["Radius"] = typeof(double)
            };
        }
    }

    // Factory for Line shapes
    public class LineFactory : IShapeFactory
    {
        public string ShapeType => "Line";

        public IShape CreateShape(params object[] parameters)
        {
            return new RectangleShape(
                (Brush)parameters[0],  // Fill
                (Brush)parameters[1],  // Stroke
                (double)parameters[2], // StrokeThickness
                (double)parameters[3], // X
                (double)parameters[4], // Y
                (double)parameters[5], // Width
                (double)parameters[6]  // Height
            );
        }

        public Dictionary<string, Type> GetParameterTypes()
        {
            return new Dictionary<string, Type>
            {
                ["Stroke"] = typeof(Brush),
                ["StrokeThickness"] = typeof(double),
                ["X1"] = typeof(double),
                ["Y1"] = typeof(double),
                ["X2"] = typeof(double),
                ["Y2"] = typeof(double)
            };
        }
    }

    // Factory for Triangle shapes
    public class TriangleFactory : IShapeFactory
    {
        public string ShapeType => "Triangle";

        public IShape CreateShape(params object[] parameters)
        {
            return new RectangleShape(
                (Brush)parameters[0],  // Fill
                (Brush)parameters[1],  // Stroke
                (double)parameters[2], // StrokeThickness
                (double)parameters[3], // X
                (double)parameters[4], // Y
                (double)parameters[5], // Width
                (double)parameters[6]  // Height
            );
        }

        public Dictionary<string, Type> GetParameterTypes()
        {
            return new Dictionary<string, Type>
            {
                ["Fill"] = typeof(Brush),
                ["Stroke"] = typeof(Brush),
                ["StrokeThickness"] = typeof(double),
                ["X"] = typeof(double),
                ["Y"] = typeof(double),
                ["Width"] = typeof(double),
                ["Height"] = typeof(double)
            };
        }
    }
}