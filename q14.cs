using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_2
{
    internal class q14
    {
        static void Main(string[] args)
        {
           
            Console.Write("Input the marks obtained in Maths: ");
            int maths = Convert.ToInt32(Console.ReadLine());

            Console.Write("Input the marks obtained in Physics: ");
            int physics = Convert.ToInt32(Console.ReadLine());

            Console.Write("Input the marks obtained in Chemistry: ");
            int chemistry = Convert.ToInt32(Console.ReadLine());

          
            bool subjectCriteria = (maths >= 65) && (physics >= 55) && (chemistry >= 50);

            
            int totalAll = maths + physics + chemistry;
            int totalMathsPhysics = maths + physics;

            bool totalCriteria = (totalAll >= 180) || (totalMathsPhysics >= 140);

            
            if (subjectCriteria && totalCriteria)
            {
                Console.WriteLine("The candidate is eligible for admission.");
            }
            else
            {
                Console.WriteLine("The candidate is not eligible for admission.");
            }

            Console.ReadLine();
        }
    }
}
