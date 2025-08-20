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
    
    //Square Area Method
    
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}