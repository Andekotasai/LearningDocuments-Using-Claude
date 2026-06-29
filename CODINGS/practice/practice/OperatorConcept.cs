using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.Xml;

namespace practice { 
public class OperatorConcept
    {
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public Details details { set; get; }
        // Fixed method signature and implementation for operator overloading
      
        public static bool operator ==(OperatorConcept opt1,OperatorConcept opt2)
        {
          return  opt1.details.id == opt2.details.id ? true : false;
        }
        public static bool operator !=(OperatorConcept opt1, OperatorConcept opt2)
        {
            return opt1.details.id != opt2.details.id ? true : false;
        }
    }

    public class Details
    {
        public int id { get; set; }
        public string? name { get; set; }
    }
}


