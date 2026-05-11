namespace Day1_Activity3_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter temperature in celsius");
            double celsius = double.Parse(Console.ReadLine());
            double F = (celsius * 9 / 5 + 32);
            Console.WriteLine(celsius + "°C is equal to " + F + "°F");


           






        }
    }
}
