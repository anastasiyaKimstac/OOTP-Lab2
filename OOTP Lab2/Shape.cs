using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace OOTP_Lab2
{
    // Interface for all shapes - no drawing methods here
    public interface IShape
    {
        string ShapeType { get; }
        Brush Fill { get; set; }
        Brush Stroke { get; set; }
        double StrokeThickness { get; set; }
        Dictionary<string, object> GetProperties();
        void SetProperty(string name, object value);
    }

    // Abstract base class for all shapes
    public abstract class ShapeBase : IShape
    {
        public abstract string ShapeType { get; }
        public Brush Fill { get; set; }
        public Brush Stroke { get; set; }
        public double StrokeThickness { get; set; }

        protected ShapeBase(Brush fill, Brush stroke, double strokeThickness)
        {
            Fill = fill;
            Stroke = stroke;
            StrokeThickness = strokeThickness;
        }

        public abstract Dictionary<string, object> GetProperties();
        public abstract void SetProperty(string name, object value);
    }
}