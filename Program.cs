namespace Challenge4._1
{
    internal class Program
    {
        static bool IfNumberContains3(int number)
        {
            while (number > 0)
            {
                int digit = number % 10;
                if (digit == 3) 
                { 
                    return true;
                }
                number /= 10;
            }
            return false;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your int.");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(number);
            if (IfNumberContains3(number) == true)
            {
                Console.WriteLine("The number contains a 3.");
            }
            else
            {
                Console.WriteLine("The number does not contain a 3.");
            }
        }
    }
}
