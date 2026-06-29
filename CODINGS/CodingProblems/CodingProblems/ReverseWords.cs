using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class ReverseWords
    {
        public static void RevWords()
        {
            string name = "Reverse a word in a string";
            StringBuilder build = new StringBuilder();

            IEnumerable<string> str=name.Split(" ").Reverse().ToList();

            Stack<string> stk = new Stack<string>(name.Split(" ").Reverse());

            List<string> str1 = name.Split(" ").Reverse().ToList();
            
           
            for(int i = 0; i < str.Count(); i++)
            {
                if (i != str.Count() - 1)
                {
                    build.Append(str1[i] + " ");
                }
                else
                {
                    build.Append(str1[i]);
                }
            }
            Console.WriteLine(build);

            StringBuilder build1 = new StringBuilder();
            foreach (var dt in str)
            {
                build1.Append(dt+" ");
            }
            Console.WriteLine(build1);


            StringBuilder build2 = new StringBuilder();
            //int k = name.Length - 1;
            //for (int i = name.Length - 1; i >= 0; i--)
            //{
            //    if (Char.IsWhiteSpace(name[i]))
            //    {
            //        for(int j = i+1; j <= k; j++)
            //        {
            //            build2.Append(name[j]);
            //            if (j == k)
            //            {
            //                build2.Append(" ");
            //            }
            //        }
            //        k = i-1;

            //    }
            //    else if (i == 0)
            //    {
            //        for (int j = i; j <= k; j++)
            //        {
            //            build2.Append(name[j]);

            //        }
            //    }

            //}
            //Console.WriteLine(build2);


        }
    }
}
