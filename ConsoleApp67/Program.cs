using list;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp67
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ints = { 1, 2, 3,4,5,6,7 };
            Console.WriteLine(BuildList(ints));

            Node<int> lst=BuildList(ints);
            PrintList(lst);
            Console.WriteLine("--------------------------------");
            InBetween(lst, 4, 7);
        }
        public static void InBetween(Node<int> lst, int num1, int num2)
        {
            for (int i = 1; i < num1; i++)
            {
                lst=lst.GetNext();
                
            }
            for (int j = num1; j <= num2; j++)
            {
                Console.WriteLine(lst.GetValue());
                lst = lst.GetNext();
            }
        }



        public static Node<int> BuildList(int[] arr)
        {
            Node<int> first = new Node<int>(arr[0]);
            Node<int> last = first;
            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<int>(arr[i]));
                last = last.GetNext();
            }
            return first;
        }



        public static void PrintList(Node<int> first)
        {
            while (first != null)
            {
                Console.Write(first + "---->");
                first = first.GetNext();
            }
            Console.WriteLine();
        }


    }
}
