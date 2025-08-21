using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_2
{
    internal class q9
    {
        static void FindTwoUniqueNumbers(int[] arr)
        {
            int xorAll = 0;
            foreach (int num in arr)
            {
                xorAll ^= num;
            }
            
            int rightmostSetBit = xorAll & -xorAll;
            int x = 0, y = 0;          
            foreach (int num in arr)
            {
                if ((num & rightmostSetBit) != 0)
                    x ^= num;
                else
                    y ^= num;
            }          
            if (x < y)
                Console.WriteLine($"{x} {y}");
            else
                Console.WriteLine($"{y} {x}");
        }
        static void Main(string[] args)
        {          // Example 1
            Console.WriteLine("Example 1:");
            int[] arr1 = { 1, 2, 3, 2, 1, 4 };
            FindTwoUniqueNumbers(arr1);  
            // Example 2
            Console.WriteLine("Example 2:");
            int[] arr2 = { 2, 1, 3, 2 };
            FindTwoUniqueNumbers(arr2);  

            Console.ReadLine();
        }
    }
}
