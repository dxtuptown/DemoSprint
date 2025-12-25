namespace Asm2
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Nhap so thu nhat:");
            string s1 = Console.ReadLine();

            Console.WriteLine("Nhap so thu hai:");
            string s2 = Console.ReadLine();

            ListNode l1 = LinkedListAlgorithms.BuildList(s1);
            ListNode l2 = LinkedListAlgorithms.BuildList(s2);

            ListNode result = LinkedListAlgorithms.AddTwoNumbers(l1, l2);

            Console.Write("Ket qua: ");
            LinkedListAlgorithms.PrintList(result);
        }
    }

}
