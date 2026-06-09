using System;
using System.Linq;

// ═══════════════════════════════════════════════
// STEP 1: Create a simple class (like your DTO)
// ═══════════════════════════════════════════════
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
    public string Email { get; set; }
    public double Marks { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 1: Understanding GetType()");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // Create a student object with spaces in string values
        var student = new Student
        {
            Name = "  Rahul Sharma  ",
            Age = 22,
            City = "  Mumbai  ",
            Email = "  rahul@gmail.com  ",
            Marks = 85.5
        };

        // GetType() tells you WHAT TYPE this object is
        var type = student.GetType();
        Console.WriteLine($"Type of student object: {type.Name}");
        // Output: Student
        Console.WriteLine();


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 2: Understanding GetProperties()");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // GetProperties() returns ALL properties of the class
        var allProperties = type.GetProperties();

        Console.WriteLine($"Total properties in Student class: {allProperties.Length}\n");

        // Let's see what each PropertyInfo contains
        foreach (var prop in allProperties)
        {
            Console.WriteLine($"  Property Name : {prop.Name}");
            Console.WriteLine($"  Property Type : {prop.PropertyType.Name}");
            Console.WriteLine($"  Can Read      : {prop.CanRead}");
            Console.WriteLine($"  Can Write     : {prop.CanWrite}");
            Console.WriteLine();
        }
        // Output:
        // Property Name: Name,     Type: String,  CanRead: True, CanWrite: True
        // Property Name: Age,      Type: Int32,   CanRead: True, CanWrite: True
        // Property Name: City,     Type: String,  CanRead: True, CanWrite: True
        // Property Name: Email,    Type: String,  CanRead: True, CanWrite: True
        // Property Name: Marks,    Type: Double,  CanRead: True, CanWrite: True


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 3: Understanding GetValue()");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // GetValue() reads a property's value from a specific object
        foreach (var prop in allProperties)
        {
            var value = prop.GetValue(student);
            Console.WriteLine($"  {prop.Name} = \"{value}\"");
        }
        Console.WriteLine();
        // Output:
        // Name = "  Rahul Sharma  "
        // Age = "22"
        // City = "  Mumbai  "
        // Email = "  rahul@gmail.com  "
        // Marks = "85.5"


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 4: Filter Only String Properties");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // Use .Where() to keep only string properties
        var stringProperties = allProperties
            .Where(p => p.PropertyType == typeof(string)
                && p.CanRead && p.CanWrite);

        Console.WriteLine("String properties only:");
        foreach (var prop in stringProperties)
        {
            var value = prop.GetValue(student) as string;
            Console.WriteLine($"  {prop.Name} = \"{value}\"");
            Console.WriteLine($"    Length with spaces: {value.Length}");
            Console.WriteLine($"    Length after trim:  {value.Trim().Length}");
            Console.WriteLine();
        }
        // Output:
        // Name = "  Rahul Sharma  "    Length: 16, After trim: 12
        // City = "  Mumbai  "          Length: 10, After trim: 6
        // Email = "  rahul@gmail.com  " Length: 19, After trim: 15
        // (Age and Marks are NOT here because they are int and double)


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 5: Understanding SetValue()");
        Console.WriteLine("═══════════════════════════════════════════\n");

        Console.WriteLine("BEFORE trimming:");
        Console.WriteLine($"  Name  = \"{student.Name}\"");
        Console.WriteLine($"  City  = \"{student.City}\"");
        Console.WriteLine($"  Email = \"{student.Email}\"");
        Console.WriteLine();

        // Now trim each string property using SetValue()
        var stringProps = student.GetType().GetProperties()
            .Where(p => p.PropertyType == typeof(string)
                && p.CanRead && p.CanWrite);

        foreach (var prop in stringProps)
        {
            // STEP A: Read the current value
            var currentValue = prop.GetValue(student) as string;

            // STEP B: Check if it's not null
            if (currentValue != null)
            {
                // STEP C: Trim and write back
                prop.SetValue(student, currentValue.Trim());
            }
        }

        Console.WriteLine("AFTER trimming:");
        Console.WriteLine($"  Name  = \"{student.Name}\"");
        Console.WriteLine($"  City  = \"{student.City}\"");
        Console.WriteLine($"  Email = \"{student.Email}\"");
        Console.WriteLine();
        // Output:
        // Name  = "Rahul Sharma"     (spaces removed!)
        // City  = "Mumbai"           (spaces removed!)
        // Email = "rahul@gmail.com"  (spaces removed!)


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 6: Prove that non-string properties");
        Console.WriteLine("  were NOT touched");
        Console.WriteLine("═══════════════════════════════════════════\n");

        Console.WriteLine($"  Age   = {student.Age}");     // still 22
        Console.WriteLine($"  Marks = {student.Marks}");   // still 85.5
        Console.WriteLine();


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 7: Same PropertyInfo, Different Objects");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // PropertyInfo knows WHICH property, but not WHICH object
        // You can use the SAME PropertyInfo on different objects

        var student1 = new Student { Name = "  Alice  ", Age = 20, City = "  Delhi  " };
        var student2 = new Student { Name = "  Bob  ", Age = 25, City = "  Chennai  " };

        // Get the "Name" PropertyInfo once
        var nameProp = typeof(Student).GetProperty("Name");

        // Use it on different objects
        Console.WriteLine($"  student1.Name = \"{nameProp.GetValue(student1)}\"");
        Console.WriteLine($"  student2.Name = \"{nameProp.GetValue(student2)}\"");
        Console.WriteLine();

        // Same PropertyInfo, different objects → different values
        // Like a KEY that opens the "Name" door of ANY Student object


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 8: Compare Normal Way vs Reflection");
        Console.WriteLine("═══════════════════════════════════════════\n");

        var testStudent = new Student
        {
            Name = "  Test  ",
            City = "  Pune  ",
            Email = "  test@mail.com  "
        };

        // NORMAL WAY: You must know the property names at compile time
        // and write each one manually
        Console.WriteLine("Normal way (manual, one by one):");
        testStudent.Name = testStudent.Name.Trim();
        testStudent.City = testStudent.City.Trim();
        testStudent.Email = testStudent.Email.Trim();
        Console.WriteLine($"  Name  = \"{testStudent.Name}\"");
        Console.WriteLine($"  City  = \"{testStudent.City}\"");
        Console.WriteLine($"  Email = \"{testStudent.Email}\"");
        Console.WriteLine();
        // Problem: If you add a new string property "Address",
        // you must REMEMBER to add testStudent.Address = testStudent.Address.Trim()
        // If you forget, that property won't be trimmed!

        // REFLECTION WAY: Automatically finds and trims ALL string properties
        // Even if you add 10 new string properties, this code stays the same
        var testStudent2 = new Student
        {
            Name = "  Test2  ",
            City = "  Pune2  ",
            Email = "  test2@mail.com  "
        };

        Console.WriteLine("Reflection way (automatic, finds all strings):");
        foreach (var prop in testStudent2.GetType().GetProperties()
            .Where(p => p.PropertyType == typeof(string)
                && p.CanRead && p.CanWrite))
        {
            var val = prop.GetValue(testStudent2) as string;
            if (val != null)
                prop.SetValue(testStudent2, val.Trim());
        }
        Console.WriteLine($"  Name  = \"{testStudent2.Name}\"");
        Console.WriteLine($"  City  = \"{testStudent2.City}\"");
        Console.WriteLine($"  Email = \"{testStudent2.Email}\"");
        Console.WriteLine();


        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  PART 9: Practice Exercise");
        Console.WriteLine("═══════════════════════════════════════════\n");

        // TRY THIS YOURSELF:
        // 1. Add a new property "Address" to the Student class above
        // 2. Set it to "  Bangalore  " in student1 or student2
        // 3. Run the program again
        // 4. The reflection code in Part 5 will automatically trim it
        //    WITHOUT changing any trimming code!
        // That's the power of reflection.

        Console.WriteLine("  Try adding an 'Address' property to Student class");
        Console.WriteLine("  and see how reflection automatically handles it!");
        Console.WriteLine();

        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  DONE! Now you understand:");
        Console.WriteLine("  - GetType()       → what type is this object?");
        Console.WriteLine("  - GetProperties() → what properties does it have?");
        Console.WriteLine("  - .Where()        → filter to only string properties");
        Console.WriteLine("  - GetValue(obj)   → read property value from object");
        Console.WriteLine("  - SetValue(obj,v) → write new value into object");
        Console.WriteLine("═══════════════════════════════════════════");
    }
}
