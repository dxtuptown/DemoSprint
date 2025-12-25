using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asm2
{
    public class LinkedListAlgorithms
    {
        
        public static ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode dummyHead = new ListNode(0);
            ListNode current = dummyHead;
            int carry = 0;

            while (l1 != null || l2 != null || carry != 0)
            {
                int x = (l1 != null) ? l1.Value : 0;
                int y = (l2 != null) ? l2.Value : 0;

                int sum = x + y + carry;
                carry = sum / 10;

                current.Next = new ListNode(sum % 10);
                current = current.Next;

                if (l1 != null) l1 = l1.Next;
                if (l2 != null) l2 = l2.Next;
            }

            return dummyHead.Next;
        }
        
        public static ListNode BuildList(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string[] parts = input.Split(',');

            ListNode head = null;
            ListNode current = null;
            //a
            foreach (string part in parts)
            {
                int value = int.Parse(part.Trim());

                if (head == null)
                {
                    head = new ListNode(value);
                    current = head;
                }
                else
                {
                    current.Next = new ListNode(value);
                    current = current.Next;
                }
            }

            return head;
        }

        public static void PrintList(ListNode node)
        {
            Console.Write("[");
            while (node != null)
            {
                Console.Write(node.Value);
                if (node.Next != null) Console.Write(", ");
                node = node.Next;
            }
            Console.WriteLine("]");
        }

    }
}
