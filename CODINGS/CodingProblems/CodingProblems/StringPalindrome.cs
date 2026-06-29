using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class StringPalindrome
    {
        public static void CheckPal()
        {
            string name = "sas";
            int count = 0;
            int length = name.Length;
            for(int i = 0; i < name.Length / 2; i++)
            {
                if (name[i] != name[length-1 - i])
                {

                    count++;
                    Console.WriteLine("Not Palindrome");
                    break;
                }
            }
            if (count == 0)
            {
                Console.WriteLine("Palindrome");
            }
        }
    }
}
