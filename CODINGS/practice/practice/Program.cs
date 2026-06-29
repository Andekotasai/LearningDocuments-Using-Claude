// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using instance;
using Microsoft.AspNetCore.Identity;
using practice;

Console.WriteLine("Hello, World!");

#region staticKeyWord
Console.WriteLine("------------------staticKeyWord----------------------");
    StaticKeyWordConcept staticKeyWord = new StaticKeyWordConcept();

    Console.WriteLine(staticKeyWord.Name);
    Console.WriteLine(StaticKeyWordConcept.ClassName); //Static variable we cant access using object
#endregion

#region ExtensionMethod

    Console.WriteLine("_______EXTMethod________");
    staticKeyWord.ExtMethod("kotasai");

    ExtensionMethod.ExtMethod(staticKeyWord,"People");

    DictionaryConcept con = new DictionaryConcept();
    con.storeDetails();
    foreach (var item in con.getDectionary() )
    {
        Console.WriteLine("Step Inside");
        Console.WriteLine(item.Value);
        Console.WriteLine($"{item.Key}, {item.Value}");
   
    
    
    }

#endregion 

EmployeeClass emp = new EmployeeClass();
Employe? employe = emp.getinstance();

Console.WriteLine(employe?.x);

#region OperatorConcept

        OperatorConcept opt1 = new OperatorConcept();
        opt1.details = new Details
        {
            id = 1,
            name = "Sai"
        };

        OperatorConcept opt2 = new OperatorConcept();
        opt2.details = new Details
        {
            id = 1,
            name = "Sai"
        };

        bool dt = opt1 == opt2;
        Console.WriteLine("-------------Operator details-----------");
        Console.WriteLine(dt);


#endregion

Console.ReadKey();




namespace instance
{
    public class EmployeeClass
    {
        public Employe? getinstance()
        {
            //return null;
            return new Employe() { x = 10 };
        }
    }

    public class Employe
    {
        public int x { set; get; }
    }
}


