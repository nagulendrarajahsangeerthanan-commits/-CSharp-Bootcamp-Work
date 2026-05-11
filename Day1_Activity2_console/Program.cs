namespace Day1_Activity2_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter first name");
            string firstname = Console.ReadLine();

            Console.WriteLine("enter last name");
            string lastname = Console.ReadLine();

            Console.WriteLine("enter your favourite colour");
            string favouritecolour = Console.ReadLine();

            Console.WriteLine("user bio: " + firstname + lastname + "'s favourite colour is " + favouritecolour);
        }
    } 
}
