using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CodingProblems
{
    class Anagram
    {
        public static void CheckAnagram()
        {
            string name1 = "silent"; //Console.ReadLine();
            string name2 = "listen";// Console.ReadLine();
            int count = 0;

            if (name1?.Length == name2?.Length)
            {
                foreach(char ch in name1)
                {
                    if (!name2.Contains(ch))
                    {
                        count++;
                        Console.WriteLine("Not Anagram");
                        break;
                    }
                }

                if (count == 0)
                {
                    Console.WriteLine("Anagram");
                }
            }
            else
            {
                Console.WriteLine("Not Anagram");
            }
          
        }
    }
}
