using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class ZerosToEnd
    {
        public static void MoveZerosToEnd()
        {
            int[] data = { 0, 2, 3, 0, 6, 0, 0 };
            List<int> li= new List<int>{ 0, 2, 3, 0, 6, 0, 0 };
            int i = data.Length - 1;
            for(int j = 0; j < i; j++)
            {
                if (data[j] == 0)
                {
                   while (data[i]== 0)
                    {
                        i--;
                    }
                    int temp = data[i];
                    data[i] = data[j];
                    data[j] = temp;
                    i--;
                }
            }
            Console.WriteLine(string.Join(" ", data));

            // Second Way

            li.Sort();
            Stack<int> st = new Stack<int>(li);
            Console.WriteLine(string.Join(" ", st));


        }
    }
}
