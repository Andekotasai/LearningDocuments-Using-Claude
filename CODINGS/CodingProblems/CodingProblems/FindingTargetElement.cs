using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class FindingTargetElement
    {
        public static void TargetElement()
        {
            Console.WriteLine("Enter the value");
            int val=int.Parse(Console.ReadLine());
            List<int> list = new List<int> { 1, 2, 3, 5, 7, 8 };
            List<int> li2 = new List<int>();
            //foreach(var dt in list)
            //{
            //    int checkVal = val - dt;
            //    if (checkVal > 0 && list.Contains(checkVal) && !li2.Contains(checkVal))
            //    {
            //        li2.AddRange([checkVal, dt]);
            //        Console.WriteLine($"{dt},{checkVal}");

            //    }
            //}

            list.Sort();
            int right  = list.Count() - 1;
            int left = 0;
            while (left < right)
            {
                if (val == list[left] + list[right])
                {
                    Console.WriteLine($"{list[left]},{list[right]}");
                    left++;
                    right++;
                }
                else if (val < list[left] + list[right])
                {
                    right--;
                }
                else
                {
                    left++;
                } 
            }
          
        }
    }
}
