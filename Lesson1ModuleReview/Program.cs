namespace Lesson1ModuleReview;

class Program
{
    //Circle Area Method
    public static double AreaOfACircle(double radius)
    {
        //Set the area
        double area =  radius * radius * Math.PI;
        
        return area;
    }
    
    //Triangle Area Method
    public static double AreaOfATriangle(double baseLength, double height)
    {
        double area = 0.5 * baseLength * height;

        return area;
    }
    
    //Rectangle Area Method
    public static double AreaOfARectangle(double length, double width)
    {
        return length * width;
    }
    
    //Square Area Method
    public static double AreaOfASquare(double side)
    {
        return side * side;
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
        Console.WriteLine("How long is a side of the circle?");
        double side = double.Parse(Console.ReadLine());
        AreaOfASquare(side);
    }
}