using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class FirstNonRepeatingChar
    {
        public static void FirstNonRepeatingCharacter()
        {
            string name = "kotasai";
            
            List<char> charList=name.ToCharArray().ToList();
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach(char ch in name)
            {
                if (dict.ContainsKey(ch))
                {
                    dict[ch]++;
                }
                else
                {
                    dict[ch] = 1;
                }
                
            }

            foreach(var key in dict.Keys)
            {
                if (dict[key] == 1)
                {
                    Console.WriteLine($"{key}==>{dict[key]}");
                    //break;
                }
            }
        }
    }
}
