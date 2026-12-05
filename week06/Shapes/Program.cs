using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>
        {
            new Square("Red", 3),
            new Rectangle("Blue", 4, 5),
            new Circle("Green", 6),
            new Square("Yellow", 2.5),
            new Rectangle("Purple", 7.5, 2)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(
                $"The {shape.GetColor()} shape has an area of {shape.GetArea():F2}."
            );
        }
    }
}