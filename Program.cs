// See https://aka.ms/new-console-template for more information
using Week1ObjectOriented.Classes;

class Program
{
    static void Main(string[] args)
    {
        var square = new Square(10);
        var circle = new Circle(2);
        try {
            square.SetArea(2);
            Console.WriteLine("The area of the square :" + square.GetArea());
            Console.WriteLine("The area of Circle :" + circle.GetArea());
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        //square.setSide(5);

        ShapeColourHelper.AddColour(square);
        Console.WriteLine("Added Colour of square:"+square.Colour);
        ShapeColourHelper.ChangeColour(square);
        Console.WriteLine("Changed Colour of Square:"+square.Colour);

        ShapeColourHelper.AddColour(circle);
        Console.WriteLine("Added Colour of circle:" + circle.Colour);
        ShapeColourHelper.ChangeColour(circle);
        Console.WriteLine("Changed Colour of circle:" + circle.Colour);

        Console.ReadLine();
    }
}
