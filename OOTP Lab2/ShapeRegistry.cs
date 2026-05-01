using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;


namespace OOTP_Lab2
{
    // Registry that manages all available shape types
    public static class ShapeRegistry
    {
        private static Dictionary<string, IShapeFactory> _factories = new Dictionary<string, IShapeFactory>();

        // Static constructor - registers all available shapes
        static ShapeRegistry()
        {
            // Auto-register all factories using reflection
            // This allows adding new shapes without modifying ANY existing code
            AutoRegisterFactories();
        }

        // Automatic registration using reflection
        private static void AutoRegisterFactories()
        {
            // Get all types that implement IShapeFactory
            var factoryTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IShapeFactory).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var factoryType in factoryTypes)
            {
                try
                {
                    var factory = Activator.CreateInstance(factoryType) as IShapeFactory;
                    if (factory != null && !_factories.ContainsKey(factory.ShapeType))
                    {
                        _factories.Add(factory.ShapeType, factory);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to create factory: {factoryType.Name}, Error: {ex.Message}");
                }
            }
        }

        public static IShapeFactory GetFactory(string shapeType)
        {
            if (_factories.ContainsKey(shapeType))
                return _factories[shapeType];
            return null;
        }

        public static List<string> GetAvailableShapeTypes()
        {
            return _factories.Keys.ToList();
        }

        public static IShape CreateShape(string shapeType, params object[] parameters)
        {
            var factory = GetFactory(shapeType);
            if (factory != null)
                return factory.CreateShape(parameters);
            return null;
        }
    }
}