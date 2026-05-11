namespace Day1_Activity5_console
{
   
    
        class Program
        {
            static void Main()
            {
                // Rectangle area
                Console.WriteLine("Enter the width of the rectangle: ");
                double width = double.Parse(Console.ReadLine());

                Console.WriteLine("Enter the height of the rectangle: ");
                double height = double.Parse(Console.ReadLine());

                double rectangleArea = width * height;
                Console.WriteLine("Area of the rectangle: " + rectangleArea);

                // Circle area
                Console.WriteLine("Enter the radius of the circle: ");
                double radius = double.Parse(Console.ReadLine());

                double circleArea = Math.PI * radius * radius;
                Console.WriteLine("Area of the circle: " + circleArea);
            }
        }




    }
    

