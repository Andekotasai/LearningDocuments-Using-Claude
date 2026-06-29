using System.Runtime.CompilerServices;

namespace practice
{
    public class DictionaryConcept
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();


        public void storeDetails()
        {
            this.dict.Add("name", "Kotasai");
            this.dict.Add("Age", "26");

        }
        public Dictionary<string, string> getDectionary()
        {
            
            dict["name"] = "Sai";
            return this.dict;
        }
    }
   
}
