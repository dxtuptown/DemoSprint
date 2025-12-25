
namespace Asm4
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== BUBBLE SORT ===");
            Console.Write("Nhap so phan tu N: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr1 = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap phan tu thu " + (i+1) + ": ");
                arr1[i] = int.Parse(Console.ReadLine());
            }
            SortingAlgorithms.BubbleSort(arr1);



            Console.WriteLine("=== SELECTION SORT ===");
            Console.Write("Nhap so phan tu N: ");
            int m = int.Parse(Console.ReadLine());
            int[] arr2 = new int[m];
            for (int i = 0; i < m; i++)
            {
                Console.Write("Nhap phan tu thu " + (i+1) + ": ");
                arr2[i] = int.Parse(Console.ReadLine());
            }
            SortingAlgorithms.SelectionSort(arr2);
        }
    }
}
