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
        return 0.5 * baseLength * height;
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
        Console.WriteLine("Hello, World!");
    }
}