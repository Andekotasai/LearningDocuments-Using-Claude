using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CodingProblems
{
    class CharacterOccurance
    {
        public static void CharacterOcc()
        {
            string name = "kotasaiande";
            Dictionary<char, int> occurance = new Dictionary<char, int>();
            foreach(var dt in name)
            {
                 
                if (occurance.ContainsKey(dt))
                {
                    occurance[dt]++;
                }
                else
                {
                    occurance[dt] = 1;
                }
            }

            foreach(var dt in occurance.Keys)
            {
                Console.WriteLine($"{dt} ==> {occurance[dt]}");
            }
        }
    }
}
