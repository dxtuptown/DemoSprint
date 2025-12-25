namespace Asm3
{
    public class QueueAndStackAndRecursion
    {
        
        public static void StackPop(string input)
        {
            input = input.Replace(" ", "");
            char[] stack = new char[input.Length]; 
            int top = -1;
            Console.Write("Gia tri pop: ");
            foreach (char c in input)
            {
                if (c == '*')
                {
                    if (top >= 0)
                    {   
                        Console.Write(stack[top] + " ");
                        top--;
                    }
                }
                else
                {
                    top++;
                    stack[top] = c;
                }
            }
            Console.WriteLine();
        }

        public static void ReverseString(string input)
        {
            char[] stack = new char[input.Length];
            int top = -1;
            foreach (char c in input)
            {
                top++;
                stack[top] = c;
            }

            Console.Write("Chuoi dao nguoc: ");
            while (top >= 0)
                {
                Console.Write(stack[top]);
                top--;
            }
            Console.WriteLine();
        }
        
        public static void QueueGet(string input)
        {
            input = input.Replace(" ", "");
            char[] queue = new char[input.Length];  
            int front = 0, rear = 0;

            Console.Write("Gia tri get: ");
            foreach (char c in input)
            {
                if (c == '*')
                {
                    if (front < rear)
                    {
                        Console.Write(queue[front] + " ");
                        front++;
                    }
                }
                else
                {
                    queue[rear] = c;
                    rear++;
                }
            }
            Console.WriteLine();
        }

        public static void Fibonacci(int n)
        {
            int[] fib = new int[n];
            fib[0] = 0;
            if (n > 1)
                fib[1] = 1;

            for (int i = 2; i < n; i++)
                fib[i] = fib[i - 1] + fib[i - 2];

            Console.Write("Fibonacci: ");
            for (int i = 0; i < n; i++)
                Console.Write(fib[i] + " ");
            Console.WriteLine();
        }

        public static void Factorial(int n)
        {
            int result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            Console.WriteLine("Factorial of " + n + " is: " + result);
        }
    }
}
