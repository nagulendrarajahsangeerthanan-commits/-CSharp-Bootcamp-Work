namespace Day1_Activity4_console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter first number");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter second number");
            int num2 = int.Parse(Console.ReadLine());

            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            double quotient = (double)num1/num2 ;

            Console.WriteLine( "sum = " + sum);
            Console.WriteLine("difference = " + difference);
            Console.WriteLine("product = " +product);
            Console.WriteLine("quotient = " +quotient);

            

            
            
            

        }
    }
}
