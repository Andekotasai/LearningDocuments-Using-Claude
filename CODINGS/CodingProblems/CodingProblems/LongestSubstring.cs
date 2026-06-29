using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class LongestSubstring
    {
        public static void FindingLongestSubString()
        {
            string name = "abcadacdeba";
            string find = "";
            Dictionary<string, int> charlen = new Dictionary<string, int>();
            int count = 0;
            for(int p=0; p < name.Length - count; p++)
            {
                find = "";
                for (int i = p; i < name.Length; i++)
                {

                    if (!find.Contains(name[i]))
                    { 
                        find += name[i];
                    }
                    else
                    {
                        break;
                    }
                    
                }
                charlen[find] = find.Length;
                if (count < find.Length)
                {
                    count = find.Length;
                }

                
            }
            Console.WriteLine(count);

            foreach(var dt in charlen.Keys)
            {
                Console.WriteLine($"{dt}==>{charlen[dt]}");
            }
            
           
        }
    }
}
