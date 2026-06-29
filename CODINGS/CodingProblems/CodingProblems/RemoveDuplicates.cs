using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class RemoveDuplicates
    {
        public static void RemoveDuplicatesFromString()
        {
            string name = "andekotasai";
            //HashSet<char> hset = new HashSet<char>(name.ToCharArray());
            //Console.WriteLine(string.Join("", hset));
            List<char> li = new List<char>();
            foreach (char ch in name)
            {
                if (!li.Contains(ch))
                {
                    li.Add(ch);
                }
            }
            
            Console.WriteLine(string.Join("", li));
        }
    }
}
