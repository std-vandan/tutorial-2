using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_2
{
    internal class q12
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of elements in the array: ");
            int N = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[N];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < N; i++)
            {
                Console.Write($"Element {i + 1}: ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Enter the element to search: ");
            int target = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < N; i++)
            {
                if (arr[i] == target)
                {
                    found = true;
                    break;
                }
            }

            if (found)
                Console.WriteLine("1"); 
            else
                Console.WriteLine("0"); 

            Console.ReadLine();
        }
    }
}
