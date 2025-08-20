namespace Lesson1ModuleReview;

class Program
{
    //Circle Area Method
    public static double AreaOfACircle(double radius)
    {
        //Set the area
        double area =  radius * radius * Math.PI;
        
        Console.WriteLine($"The area of a circle is {area}");
        return area;
    }
    
    //Triangle Area Method
    public static double AreaOfATriangle(double baseLength, double height)
    {
        //Set the area
        double area = 0.5 * baseLength * height;
        Console.WriteLine($"The area of an triangle is {area}");
        return area;
    }
    
    //Rectangle Area Method
    public static double AreaOfARectangle(double length, double width)
    {
        //Set the area
        double area = length * width;
        Console.WriteLine($"The area of an arectangle is {area}");
        return area;
    }
    
    //Square Area Method
    public static double AreaOfASquare(double side)
    {
        //Set the area
        double area =  side * side;
        Console.WriteLine($"The area of a square is {area}");
        return area;
    }
    
    static void Main(string[] args)
    {
        //Call AreaOfACircle Method
        Console.WriteLine("What is the radius of the circle?");
        double radius = double.Parse(Console.ReadLine());
        AreaOfACircle(radius);
        
        //Call AreaOfATriangle
        Console.WriteLine("What is the Base Length of the triangle?");
        double baseLength = double.Parse(Console.ReadLine());
        Console.WriteLine("What is the height of the triangle?");
        double height = double.Parse(Console.ReadLine());
        AreaOfATriangle(baseLength, height);
        
        //Call AreaOfARectangle
        Console.WriteLine("What is the length of the rectangle?");
        double length = double.Parse(Console.ReadLine());
        Console.WriteLine("What is the width of the rectangle?");
        double width = double.Parse(Console.ReadLine());
        AreaOfARectangle(length, width);
        
        //Call AreaOfASquare
        Console.WriteLine("How long is a side of the square?");
        double side = double.Parse(Console.ReadLine());
        AreaOfASquare(side);
    }
}