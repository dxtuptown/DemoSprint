using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asm4
{
    public class SortingAlgorithms
    {
        public static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            Console.WriteLine("\nCac buoc Bubble Sort:");
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
                PrintArray(arr);
            }
            Console.WriteLine("Mang sau khi sap xep:");
            PrintArray(arr);
        }        
        public static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            Console.WriteLine("\nCac buoc Selection Sort:");
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
                PrintArray(arr);
            }
            Console.WriteLine("Mang sau khi sap xep:");
            PrintArray(arr);
        }

        private static void PrintArray(int[] arr)
        {
            Console.Write("[");
            foreach (int i in arr)
                Console.Write(i + " ");
            Console.WriteLine("]");
        }
    }
}
