/*Write a C# Sharp program to accept a coordinate point in an XY coordinate system and determine in which quadrant the coordinate point lies.

Test Data :

Input the value for X coordinate :7

Input the value for Y coordinate :9

Expected Output :

The coordinate point (7,9) lies in the First quadrant.*/




using System.Diagnostics.CodeAnalysis;

Console.WriteLine("Please enter x coordinate");
int x = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Please exter y coordinate");
int y = Convert.ToInt32(Console.ReadLine());





if (x > 0 && y > 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies in the First Quadrant.");
}
else if (x < 0 && y > 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies in the Second Quadrant.");
}
else if (x < 0 && y < 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies in the Third Quadrant.");
}
else if (x > 0 && y < 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies in the Fourth Quadrant.");
}
else if (x == 0 && y != 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies on the Y-axis.");
}
else if (y == 0 && x != 0)
{
    Console.WriteLine($"The point ({x}, {y}) lies on the X-axis.");
}
else
{
    Console.WriteLine($"The point ({x}, {y}) is at the origin.");
}
    