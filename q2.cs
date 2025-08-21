using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_2
{
    internal class q2
    {
        static void Main(string[] args)
        {           
           int a = 100;
           
            if (a < 20)
           {
                Console.WriteLine("a is less than 20");
            }
            else
            {             
                Console.WriteLine("a is not less than 20");  // ← Missing statement-1
            }
            Console.WriteLine("value of a is : {0}", a);     // ← Missing statement-2

            Console.ReadLine();
        }
    }
}