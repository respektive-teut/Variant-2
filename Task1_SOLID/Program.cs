using System;
using System.Collections.Generic;

public interface IShape
{
    double GetArea();
}

public class Circle : IShape
{
    public double Radius;
    public Circle(double radius) { Radius = radius; }
    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : IShape
{
    public double Width, Height;
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    public double GetArea() { return Width * Height; }
}
public class Triangle : IShape
{
    public double Base, Height;
    public Triangle(double b, double height)
    {
        Base = b;
        Height = height;
    }
    public double GetArea() { return Base * Height / 2; }
}

public class AreaCalculator
{
    public double TotalArea(List<IShape> shapes)
    {
        double total = 0;
        foreach (IShape shape in shapes)
            total += shape.GetArea();
        return total;
    }
}

class Program
{
    static void Main()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Circle(3),
            new Rectangle(4, 5),
            new Triangle(6, 4)
        };
        AreaCalculator calculator = new AreaCalculator();
        Console.WriteLine($"Загальна площа: {calculator.TotalArea(shapes):F2}");
    }
}
