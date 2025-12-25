namespace Asm3
{
    public class Program
    {
        private static void Main(string[] args)
        {

            //Console.WriteLine("\nStack Simulation:");
            //var stackOut = Form2.SimulateStack("EASY**Q*");
            //Console.WriteLine(string.Join("", stackOut));



            //Console.WriteLine("Queue Simulation:");
            //var queueOut = Form2.SimulateQueue("EASY**Q*");
            //Console.WriteLine(string.Join("", queueOut));


            Console.Write("\nNhap chuoi can dao: ");
            string p2 = Console.ReadLine();
            QueueAndStackAndRecursion.ReverseString(p2);



            Console.Write("\nNhap so Fibonacci: ");
            int n1 = int.Parse(Console.ReadLine());
            QueueAndStackAndRecursion.Fibonacci(n1);

            Console.Write("\nNhap so Factorial: ");
            int n2 = int.Parse(Console.ReadLine());
            QueueAndStackAndRecursion.Factorial(n2);
            Console.ReadLine();
        }
    }

}
