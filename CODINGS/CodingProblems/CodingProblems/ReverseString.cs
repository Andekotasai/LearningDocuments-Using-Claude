using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class ReverseString
    {
        public void RevString()
        {
            string name = "kotasai";
            StringBuilder str = new StringBuilder();
            StringBuilder str1 = new StringBuilder();

            IEnumerable<char> val = name.ToCharArray().ToList();

            Stack<char> stk = new Stack<char>(name.ToCharArray());

            foreach (var dr in stk)
            {
                str.Append(dr);
            }
            Console.WriteLine(str);

            for (int i = name.Length - 1; i >= 0; i--)
            {
                str1.Append(name[i]);
            }
           
            Console.WriteLine(str1);



            var key = new string(name.ToCharArray());

             Console.WriteLine(key);
            Console.WriteLine(string.Join("",stk));
        }

    }
}
