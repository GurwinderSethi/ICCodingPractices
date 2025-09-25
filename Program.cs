// See https://aka.ms/new-console-template for more information
using Week1ObjectOriented.Classes;
try {


    var square = new Square(10);
    Console.WriteLine("The area of the square :" + square.GetArea());
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}
//square.setSide(5);
 var circle = new Circle(10);



ShapeHelper.AddColour(circle);
Console.WriteLine(circle.Colour);
Console.WriteLine("Area of circle :"+circle.GetArea());

// Console.WriteLine(square.GetType().BaseType);
Console.ReadLine();
