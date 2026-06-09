# C# Reflection — Complete Notes

---

## 1. What Is Reflection?

Reflection is the ability to **inspect, discover, and manipulate code at runtime** — finding out what types, properties, methods, attributes, and values exist in an object **dynamically**, instead of knowing them at compile time.

```csharp
using System.Reflection;  // The namespace where Reflection lives
```

> **💡 Real-World Analogy:** Imagine you receive a sealed gift box (an object). Normally, you'd need to know exactly what's inside to use it. Reflection is like an X-ray machine — it lets you see what's inside (discover properties), read the labels (get values), change the contents (set values), and even press buttons on the items inside (invoke methods) — all WITHOUT opening the box in the traditional way.

### Normal Code vs Reflection

```csharp
// ═══ NORMAL CODE (compile-time) ═══
// You KNOW everything while writing code
student.Name = student.Name.Trim();
// You typed "Name" directly — compiler checks it exists

// ═══ REFLECTION (runtime) ═══
// You DISCOVER things while the program is running
var prop = student.GetType().GetProperty("Name");
var value = prop.GetValue(student) as string;
prop.SetValue(student, value.Trim());
// "Name" is just a string — discovered at runtime
```

### Why Does Reflection Exist?

Because sometimes you **don't know** the type or structure of an object at compile time:

```csharp
// Scenario 1: A filter that must work with ANY DTO
void TrimStrings(object anyDto)  // could be ProductDto, OrderDto, UserDto...
{
    // You can't write: anyDto.Name.Trim() — compiler doesn't know "Name" exists
    // Reflection lets you discover and access properties dynamically
}

// Scenario 2: A framework loading plugins from external DLLs
// You don't know what classes exist in the plugin at compile time

// Scenario 3: ASP.NET Core discovering your controllers automatically
// The framework doesn't know YOUR controller names — it uses reflection to find them
```

---

## 2. The `System.Reflection` Namespace

### 2.1 What Needs `using System.Reflection`?

| Feature | Needs `using System.Reflection`? | Why? |
|---------|----------------------------------|------|
| `GetType()` | ❌ No | Belongs to `System.Object` (available everywhere) |
| `typeof()` | ❌ No | C# language keyword (built into the language) |
| `GetProperties()` | ✅ Yes | Returns `PropertyInfo[]` from `System.Reflection` |
| `GetProperty("Name")` | ✅ Yes | Returns `PropertyInfo` from `System.Reflection` |
| `GetMethods()` | ✅ Yes | Returns `MethodInfo[]` from `System.Reflection` |
| `GetMethod("Execute")` | ✅ Yes | Returns `MethodInfo` from `System.Reflection` |
| `GetValue()` / `SetValue()` | ✅ Yes | Methods on `PropertyInfo` |
| `Invoke()` | ✅ Yes | Method on `MethodInfo` |
| `GetCustomAttributes()` | ✅ Yes | For reading attributes like [Required] |
| `GetConstructors()` | ✅ Yes | Returns `ConstructorInfo[]` |
| `GetFields()` | ✅ Yes | Returns `FieldInfo[]` |

### 2.2 Key Classes in System.Reflection

```csharp
Type            // Represents a class/type — the starting point for all reflection
PropertyInfo    // Represents a property (Name, Type, Get/Set methods)
MethodInfo      // Represents a method (Name, Parameters, Return type)
ConstructorInfo // Represents a constructor
FieldInfo       // Represents a field (private variables)
ParameterInfo   // Represents a method parameter
EventInfo       // Represents an event
```

---

## 3. Complete Reflection Capability Map

| Capability | Method(s) | What It Does |
|-----------|-----------|-------------|
| Discover type | `GetType()`, `typeof()` | Find out what class an object is |
| Inspect properties | `GetProperties()`, `GetProperty()` | List all properties of a class |
| Read property values | `PropertyInfo.GetValue()` | Read a property's value from an object |
| Write property values | `PropertyInfo.SetValue()` | Change a property's value in an object |
| Inspect methods | `GetMethods()`, `GetMethod()` | List all methods of a class |
| Call methods dynamically | `MethodInfo.Invoke()` | Call a method without knowing it at compile time |
| Inspect attributes | `GetCustomAttributes()` | Check [Required], [HttpGet], [Authorize], etc. |
| Create objects | `Activator.CreateInstance()` | Create an object without using `new` keyword |
| Inspect constructors | `GetConstructors()` | List all constructors and their parameters |
| Inspect fields | `GetFields()` | List all fields (private/public variables) |
| Check inheritance | `IsAssignableFrom()`, `IsSubclassOf()` | Check parent-child class relationships |
| Check interfaces | `GetInterfaces()` | List all interfaces a class implements |

---

## 4. `GetType()` — Discover Type from an Object

### 4.1 What Is It?

- A **method** that exists on **every object** in C# (inherited from `System.Object`)
- Returns the **actual runtime type** of the object
- Called on an **object instance**
- Resolved at **runtime** (while the program is running)

### 4.2 Syntax and Usage

```csharp
var student = new Student { Name = "Rahul", Age = 22 };

Type type = student.GetType();

Console.WriteLine(type.Name);       // "Student"
Console.WriteLine(type.FullName);   // "MyApp.Models.Student"
Console.WriteLine(type.Namespace);  // "MyApp.Models"
Console.WriteLine(type.Assembly);   // "MyApp, Version=1.0.0.0, ..."
```

### 4.3 Key Characteristic: Discovers ACTUAL Type

Even if the variable is declared as a parent type, `GetType()` returns the **real** type:

```csharp
object myVar = "Hello World";
Console.WriteLine(myVar.GetType().Name);  // "String" (NOT "Object")

IActionResult result = new OkObjectResult(data);
Console.WriteLine(result.GetType().Name);  // "OkObjectResult" (NOT "IActionResult")

Animal pet = new Dog();
Console.WriteLine(pet.GetType().Name);    // "Dog" (NOT "Animal")
```

### 4.4 Null Danger

```csharp
Student student = null;
student.GetType();  // ❌ CRASH! NullReferenceException

// Always check for null first:
if (student != null)
{
    var type = student.GetType();  // ✅ Safe
}
```

### 4.5 When to Use `GetType()`

- You have an **object** but don't know its type
- The variable is declared as `object`, an interface, or a parent class
- In filters, middleware, or frameworks that handle **any** type
- For logging/debugging unknown objects

```csharp
// Action Filter — argument.Value could be ANY DTO
foreach (var arg in context.ActionArguments)
{
    var type = arg.Value.GetType();  // Discover what it actually is
    var props = type.GetProperties(); // Inspect its properties
}
```

---

## 5. `typeof()` — Get Type from a Class Name

### 5.1 What Is It?

- A **C# language operator** (not a method)
- Takes a **class name** directly, not an object
- Resolved at **compile time** (when building the project)
- Does NOT need any object instance

### 5.2 Syntax and Usage

```csharp
Type type = typeof(Student);

Console.WriteLine(type.Name);       // "Student"
Console.WriteLine(type.FullName);   // "MyApp.Models.Student"

// No Student object was created!
// We are just inspecting the class definition itself
```

### 5.3 Compile-Time Safety

```csharp
typeof(Student)      // ✅ Compiler checks that "Student" class exists
typeof(Studnet)      // ❌ Compile ERROR — typo caught immediately
typeof(string)       // ✅ Works with built-in types
typeof(int)          // ✅
typeof(List<string>) // ✅ Works with generic types
```

### 5.4 When to Use `typeof()`

- You **know** the exact class name while writing code
- Type comparisons (is this property a string?)
- DI registration and filter attributes
- Inspecting a class without creating an object

```csharp
// Type comparison
p.PropertyType == typeof(string)

// DI / Filter registration
[ServiceFilter(typeof(LogActionFilter))]
builder.Services.AddScoped<IProductService, ProductService>();

// Inspect class without an object
var props = typeof(Student).GetProperties();
```

---

## 6. `GetType()` vs `typeof()` — Comparison

| Feature | `GetType()` | `typeof()` |
|---------|-------------|------------|
| What is it | Method on every object | C# language operator |
| Input | An object (instance) | A class name |
| Needs an object? | ✅ YES | ❌ NO |
| Resolved when? | Runtime | Compile time |
| Typo protection | ❌ Fails at runtime | ✅ Compile error |
| Works with null? | ❌ Crashes | ✅ Always works |
| Discovers actual type? | ✅ Real runtime type | Returns exactly what you wrote |
| Use when | Unknown object type | Known class name |

### Using Both Together

In real code, you often use both in the **same statement**:

```csharp
// GetType() discovers the unknown object's type
// typeof() specifies the known type to compare against
var stringProps = argument.Value.GetType().GetProperties()
    .Where(p => p.PropertyType == typeof(string));
//              ^^^^^^^^^^^^^^^    ^^^^^^^^^^^^^^^
//              GetType() found    typeof() known
```

---

## 7. `GetProperties()` — Inspect All Properties

### 7.1 What Is It?

Returns an **array of `PropertyInfo` objects** — one for each property in the class.

### 7.2 Usage

```csharp
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

var properties = typeof(Student).GetProperties();
// Returns: PropertyInfo[3] — one for Name, Age, City

foreach (var prop in properties)
{
    Console.WriteLine($"{prop.Name} ({prop.PropertyType.Name})");
}
// Output:
// Name (String)
// Age (Int32)
// City (String)
```

### 7.3 What's Inside PropertyInfo?

```csharp
PropertyInfo prop = typeof(Student).GetProperty("Name");

prop.Name            // "Name"          — property name as string
prop.PropertyType    // typeof(string)  — the data type of the property
prop.CanRead         // true            — has a get accessor?
prop.CanWrite        // true            — has a set accessor?
prop.GetValue(obj)   // "Rahul"         — read value from an object
prop.SetValue(obj,v) //                 — write value into an object
prop.DeclaringType   // typeof(Student) — which class owns this property
```

### 7.4 Filtering Properties

```csharp
// Only string properties
var stringProps = typeof(Student).GetProperties()
    .Where(p => p.PropertyType == typeof(string));

// Only properties with [Required] attribute
var requiredProps = typeof(Student).GetProperties()
    .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null);

// Only readable and writable properties
var readWriteProps = typeof(Student).GetProperties()
    .Where(p => p.CanRead && p.CanWrite);
```

### 7.5 `GetProperty("Name")` — Get One Specific Property

```csharp
// Get ALL properties
PropertyInfo[] all = typeof(Student).GetProperties();

// Get ONE specific property by name
PropertyInfo nameProp = typeof(Student).GetProperty("Name");

// Returns null if property doesn't exist
PropertyInfo xyz = typeof(Student).GetProperty("Xyz");
// xyz = null (no such property)
```

---

## 8. `GetValue()` and `SetValue()` — Read and Write Property Values

### 8.1 `GetValue(object)` — Read a Value

Means: "Go into THIS object and read the property I represent."

```csharp
var student = new Student { Name = "  Rahul  ", Age = 22 };
var nameProp = typeof(Student).GetProperty("Name");

var value = nameProp.GetValue(student);
Console.WriteLine(value);  // "  Rahul  "

// Equivalent to:
Console.WriteLine(student.Name);  // "  Rahul  "
```

### 8.2 Why Pass the Object?

`PropertyInfo` knows WHICH property, but not WHICH object:

```csharp
var student1 = new Student { Name = "Alice" };
var student2 = new Student { Name = "Bob" };

var nameProp = typeof(Student).GetProperty("Name");

nameProp.GetValue(student1);  // "Alice"
nameProp.GetValue(student2);  // "Bob"
// Same property, different objects, different values
```

> **💡 Analogy:** `PropertyInfo` is a **key** labeled "Name door." You must tell it which **house** (object) to enter.

### 8.3 `SetValue(object, value)` — Write a Value

Means: "Go into THIS object and set the property I represent to THIS value."

```csharp
var student = new Student { Name = "  Rahul  " };
var nameProp = typeof(Student).GetProperty("Name");

Console.WriteLine(student.Name);  // "  Rahul  " (before)

nameProp.SetValue(student, "Rahul");

Console.WriteLine(student.Name);  // "Rahul" (after — changed!)

// Equivalent to:
student.Name = "Rahul";
```

### 8.4 Complete Read → Modify → Write Pattern

This is the pattern used in the Action Filter:

```csharp
var student = new Student
{
    Name = "  Rahul  ",
    Age = 22,
    City = "  Mumbai  "
};

var stringProps = student.GetType().GetProperties()
    .Where(p => p.PropertyType == typeof(string)
        && p.CanRead && p.CanWrite);

foreach (var prop in stringProps)
{
    // Step 1: READ the current value
    var currentValue = prop.GetValue(student) as string;

    // Step 2: MODIFY it
    if (currentValue != null)
    {
        var trimmedValue = currentValue.Trim();

        // Step 3: WRITE the modified value back
        prop.SetValue(student, trimmedValue);
    }
}

// Result: Name="Rahul", Age=22, City="Mumbai"
```

---

## 9. `GetMethods()` and `Invoke()` — Discover and Call Methods

### 9.1 `GetMethods()` — List All Methods

```csharp
class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Multiply(int a, int b) => a * b;
    public string Greet(string name) => $"Hello {name}";
}

var methods = typeof(Calculator).GetMethods(
    BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

foreach (var method in methods)
{
    var parameters = method.GetParameters()
        .Select(p => $"{p.ParameterType.Name} {p.Name}");
    Console.WriteLine($"{method.Name}({string.Join(", ", parameters)}) → {method.ReturnType.Name}");
}
// Output:
// Add(Int32 a, Int32 b) → Int32
// Multiply(Int32 a, Int32 b) → Int32
// Greet(String name) → String
```

### 9.2 `GetMethod("Name")` — Get One Specific Method

```csharp
MethodInfo addMethod = typeof(Calculator).GetMethod("Add");

Console.WriteLine(addMethod.Name);            // "Add"
Console.WriteLine(addMethod.ReturnType.Name); // "Int32"
Console.WriteLine(addMethod.GetParameters().Length);  // 2
```

### 9.3 `Invoke()` — Call a Method Dynamically

```csharp
var calculator = new Calculator();

// NORMAL WAY:
var result1 = calculator.Add(5, 3);  // 8

// REFLECTION WAY:
var addMethod = typeof(Calculator).GetMethod("Add");
var result2 = addMethod.Invoke(calculator, new object[] { 5, 3 });
Console.WriteLine(result2);  // 8

// Invoke(targetObject, parameters)
//        ^^^^^^^^^^^^  ^^^^^^^^^^
//        which object   method arguments as object[]
```

### 9.4 When Is Method Invocation Useful?

```csharp
// Plugin system — calling methods from external DLLs
object plugin = LoadPlugin("MyPlugin.dll");
var method = plugin.GetType().GetMethod("Execute");
method.Invoke(plugin, null);  // Call without knowing the class

// Framework internals — ASP.NET calling your action methods
var controllerType = typeof(ProductsController);
var actionMethod = controllerType.GetMethod("GetProducts");
var result = actionMethod.Invoke(controllerInstance, new object[] { });
```

---

## 10. `GetCustomAttributes()` — Read Attributes

### 10.1 What Are Attributes?

Attributes are the `[...]` annotations on your classes, properties, and methods:

```csharp
[ApiController]                    // class attribute
[Route("api/[controller]")]        // class attribute
public class ProductsController
{
    [Required]                     // property attribute
    [StringLength(100)]            // property attribute
    public string Name { get; set; }

    [HttpGet]                      // method attribute
    [Authorize]                    // method attribute
    public IActionResult GetAll() { }
}
```

### 10.2 Reading Attributes with Reflection

```csharp
class CreateProductDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Max 100 chars")]
    public string Name { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    public string Description { get; set; }  // no attributes
}

// Find all properties that have [Required] attribute
var requiredProps = typeof(CreateProductDto).GetProperties()
    .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null);

foreach (var prop in requiredProps)
{
    var reqAttr = prop.GetCustomAttribute<RequiredAttribute>();
    Console.WriteLine($"{prop.Name}: {reqAttr.ErrorMessage}");
}
// Output:
// Name: Name is required
```

### 10.3 Check If a Class Has an Attribute

```csharp
// Does ProductsController have [ApiController]?
var hasApiController = typeof(ProductsController)
    .GetCustomAttribute<ApiControllerAttribute>() != null;

Console.WriteLine(hasApiController);  // true

// Does a method have [Authorize]?
var method = typeof(ProductsController).GetMethod("GetAll");
var hasAuth = method.GetCustomAttribute<AuthorizeAttribute>() != null;

Console.WriteLine(hasAuth);  // true
```

### 10.4 This Is How ASP.NET Core Works Internally

```csharp
// The framework uses reflection to:

// 1. Find all controllers
var controllers = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t.IsSubclassOf(typeof(ControllerBase)));

// 2. Find all action methods with [HttpGet], [HttpPost], etc.
foreach (var controller in controllers)
{
    var actions = controller.GetMethods()
        .Where(m => m.GetCustomAttribute<HttpGetAttribute>() != null
            || m.GetCustomAttribute<HttpPostAttribute>() != null);
}

// 3. Read [Route] attributes to build URL routing table
// 4. Read [Required], [Range] to run validation (ModelState)
// 5. Read [Authorize] to check authorization
```

---

## 11. `Activator.CreateInstance()` — Create Objects Dynamically

### 11.1 What Is It?

Creates an object of a type **without using the `new` keyword** — useful when you don't know the type at compile time.

### 11.2 Usage

```csharp
// NORMAL WAY — you know the class name:
var student = new Student();

// REFLECTION WAY — type is determined at runtime:
Type type = typeof(Student);
object obj = Activator.CreateInstance(type);

// obj is now a Student object, but typed as "object"
var student = (Student)obj;  // cast to use Student properties
```

### 11.3 With Constructor Parameters

```csharp
class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

// Create with constructor parameters
var product = Activator.CreateInstance(
    typeof(Product),
    new object[] { "iPhone", 999m });

Console.WriteLine(((Product)product).Name);   // "iPhone"
Console.WriteLine(((Product)product).Price);  // 999
```

### 11.4 When Is This Useful?

```csharp
// DI Container — creating services dynamically
// When you write: builder.Services.AddScoped<MyFilter>()
// The DI container internally does something like:
Type filterType = typeof(MyFilter);
var constructorParams = filterType.GetConstructors()[0].GetParameters();
// Resolve each parameter from the DI container
var filter = Activator.CreateInstance(filterType, resolvedParams);

// Plugin system — loading types from external DLLs
var assembly = Assembly.LoadFrom("MyPlugin.dll");
var pluginType = assembly.GetType("MyPlugin.MyClass");
var plugin = Activator.CreateInstance(pluginType);
```

---

## 12. `GetConstructors()` — Inspect Constructors

```csharp
class OrderService
{
    private readonly ILogger _logger;
    private readonly IOrderRepository _repo;

    public OrderService(ILogger logger, IOrderRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }
}

var constructors = typeof(OrderService).GetConstructors();

foreach (var ctor in constructors)
{
    var parameters = ctor.GetParameters();
    Console.WriteLine($"Constructor with {parameters.Length} parameters:");

    foreach (var param in parameters)
    {
        Console.WriteLine($"  {param.ParameterType.Name} {param.Name}");
    }
}
// Output:
// Constructor with 2 parameters:
//   ILogger logger
//   IOrderRepository repo

// This is EXACTLY how the DI container knows what to inject!
```

---

## 13. Inheritance and Interface Inspection

### 13.1 Check Inheritance

```csharp
// Is Student a subclass of object?
typeof(Student).IsSubclassOf(typeof(object));  // true

// Can an IActionResult variable hold an ObjectResult?
typeof(IActionResult).IsAssignableFrom(typeof(ObjectResult));  // true
```

### 13.2 List All Interfaces

```csharp
class ProductsController : ControllerBase, IDisposable
{
    public void Dispose() { }
}

var interfaces = typeof(ProductsController).GetInterfaces();

foreach (var iface in interfaces)
{
    Console.WriteLine(iface.Name);
}
// Output: IDisposable, plus any interfaces from ControllerBase
```

### 13.3 Check If a Class Implements an Interface

```csharp
bool isDisposable = typeof(ProductsController)
    .GetInterfaces()
    .Contains(typeof(IDisposable));

Console.WriteLine(isDisposable);  // true
```

---

## 14. `GetFields()` — Inspect Fields (Private Variables)

```csharp
class Student
{
    private string _secret = "hidden";
    public string Name { get; set; }
}

// Get public fields only (usually none — C# uses properties)
var publicFields = typeof(Student).GetFields();
// Usually empty — properties are preferred in C#

// Get private fields (including backing fields for properties)
var privateFields = typeof(Student).GetFields(
    BindingFlags.NonPublic | BindingFlags.Instance);

foreach (var field in privateFields)
{
    Console.WriteLine($"{field.Name} ({field.FieldType.Name})");
}
// Output:
// _secret (String)
// <Name>k__BackingField (String)   ← auto-property backing field

// You can even read/write private fields!
var secretField = typeof(Student).GetField("_secret",
    BindingFlags.NonPublic | BindingFlags.Instance);

var student = new Student();
Console.WriteLine(secretField.GetValue(student));  // "hidden"

secretField.SetValue(student, "exposed!");
Console.WriteLine(secretField.GetValue(student));  // "exposed!"
```

> **⚠️ Warning:** Accessing private fields breaks encapsulation. Only do this in testing or very specific framework scenarios.

---

## 15. Where Reflection Is Used in ASP.NET Core

ASP.NET Core uses Reflection **heavily** behind the scenes. Understanding this helps you understand the framework:

| ASP.NET Core Feature | How It Uses Reflection |
|---------------------|----------------------|
| **Controller Discovery** | Scans assemblies to find all classes inheriting `ControllerBase` |
| **Route Building** | Reads `[HttpGet]`, `[Route]`, `[HttpPost]` attributes from methods |
| **Model Binding** | Discovers DTO properties and maps JSON keys to them using `GetProperties()` |
| **Validation** | Reads `[Required]`, `[Range]`, `[StringLength]` attributes from properties |
| **Dependency Injection** | Inspects constructors using `GetConstructors()` to know what to inject |
| **Action Invocation** | Calls your action methods using `MethodInfo.Invoke()` |
| **Filter Registration** | `[ServiceFilter(typeof(...))]` uses `typeof()` to resolve filters |
| **Authorization** | Reads `[Authorize]`, `[AllowAnonymous]` attributes from controllers/actions |
| **Serialization** | `JsonSerializer` uses reflection to discover properties for JSON conversion |
| **EF Core** | Maps C# classes to database tables using property reflection |

### Example: How Model Binding Uses Reflection

When you send `{ "name": "iPhone", "price": 999 }` and your action method has `CreateProductDto product`:

```csharp
// Simplified version of what the framework does:
var dtoType = typeof(CreateProductDto);

// For each key in the JSON:
foreach (var jsonKey in jsonObject.Keys)
{
    // Find the matching property (case-insensitive)
    var prop = dtoType.GetProperty(jsonKey,
        BindingFlags.Public | BindingFlags.Instance
        | BindingFlags.IgnoreCase);

    if (prop != null)
    {
        // Convert the JSON value to the right C# type
        var value = Convert.ChangeType(jsonObject[jsonKey], prop.PropertyType);

        // Set the value on the DTO object
        prop.SetValue(dtoInstance, value);
    }
}
// "name" → finds Name property → sets "iPhone"
// "price" → finds Price property → sets 999
```

### Example: How DI Container Uses Reflection

When you write `builder.Services.AddScoped<MyFilter>()`:

```csharp
// Simplified version of what the DI container does:
Type filterType = typeof(MyFilter);

// Find the constructor
var constructor = filterType.GetConstructors()[0];

// Discover what parameters it needs
var parameters = constructor.GetParameters();
// [ILogger<MyFilter>, IMemoryCache]

// Resolve each parameter from the container
var resolvedParams = parameters
    .Select(p => serviceProvider.GetService(p.ParameterType))
    .ToArray();
// [loggerInstance, memoryCacheInstance]

// Create the filter object
var filter = Activator.CreateInstance(filterType, resolvedParams);
// MyFilter is now created with ILogger and IMemoryCache injected!
```

---

## 16. `is` Keyword vs `GetType()` vs `typeof()`

C# has three ways to work with types. They serve different purposes:

```csharp
var student = new Student { Name = "Rahul" };
object obj = student;
```

### 16.1 `GetType() == typeof()` — Exact Type Match

```csharp
// Checks EXACT type only — no inheritance
obj.GetType() == typeof(Student)   // ✅ true — exact match
obj.GetType() == typeof(object)    // ❌ false — Student ≠ object
```

### 16.2 `is` — Type Check Including Inheritance

```csharp
// Checks if the object IS that type OR inherits from it
obj is Student   // ✅ true — obj is a Student
obj is object    // ✅ true — everything is an object (parent class)
```

### 16.3 `is` with Pattern Matching — Check + Cast + Variable

```csharp
// Checks type + casts + creates a typed variable — all in one line
if (obj is Student s)
{
    Console.WriteLine(s.Name);  // "Rahul" — can use Student properties
}

// Used in filters:
if (context.Result is ObjectResult objResult)
{
    var data = objResult.Value;  // access ObjectResult-specific property
}
```

### 16.4 When to Use Which

| Scenario | Use | Example |
|----------|-----|---------|
| Check exact type only | `GetType() == typeof()` | `ex.GetType() == typeof(ArgumentException)` |
| Check type including inheritance | `is` | `obj is Student` |
| Check + cast + use | `is` with variable | `if (result is ObjectResult obj)` |
| Discover unknown type | `GetType()` | `argument.Value.GetType()` |
| Reference a known type | `typeof()` | `typeof(string)`, `typeof(Student)` |

---

## 17. Performance Considerations

Reflection is **slower** than normal code because it does extra work at runtime:

```csharp
// NORMAL CODE — fast (compiled to direct memory access)
student.Name = "Rahul";
// Takes: ~1 nanosecond

// REFLECTION — slower (lookups, type checking, boxing)
var prop = student.GetType().GetProperty("Name");
prop.SetValue(student, "Rahul");
// Takes: ~100-500 nanoseconds
```

### When Reflection Performance Is Fine

- **Filters** — runs once per request, not millions of times
- **Application startup** — discovering controllers, building routes (runs once)
- **DI container** — resolving services (cached after first resolution)
- **Configuration** — reading settings at startup

### When to Avoid Reflection

- **Hot loops** — code that runs millions of times per second
- **Game engines** — frame-rate sensitive code
- **High-frequency trading** — microsecond-sensitive operations

> **💡 Key Point:** In ASP.NET Core filters, reflection performance is perfectly fine. A web request takes 5-50 milliseconds. Reflection adds 0.001 milliseconds. The database query is 1000x slower than reflection.

---

## 18. Common Mistakes

### 18.1 Using `typeof()` When You Should Use `GetType()`

```csharp
void TrimAllStrings(object anyDto)
{
    // ❌ Only works for Student — useless for other DTOs
    var props = typeof(Student).GetProperties();

    // ✅ Works for ANY class
    var props = anyDto.GetType().GetProperties();
}
```

### 18.2 Creating an Object Just to Use `GetType()`

```csharp
// ❌ Wasteful — created an object for nothing
var temp = new Student();
var props = temp.GetType().GetProperties();

// ✅ No object needed
var props = typeof(Student).GetProperties();
```

### 18.3 Forgetting Null Check

```csharp
// ❌ Crashes if argument.Value is null
var type = argument.Value.GetType();

// ✅ Safe
if (argument.Value != null)
{
    var type = argument.Value.GetType();
}
```

### 18.4 Forgetting `BindingFlags` for Non-Public Members

```csharp
// ❌ Only finds public properties
var props = typeof(Student).GetProperties();

// ✅ Finds private, protected, and public properties
var allProps = typeof(Student).GetProperties(
    BindingFlags.Public | BindingFlags.NonPublic
    | BindingFlags.Instance);
```

---

## 19. Quick Reference Summary

| What You Want | Method | Example |
|--------------|--------|---------|
| Get type from object | `GetType()` | `student.GetType()` |
| Get type from class name | `typeof()` | `typeof(Student)` |
| List all properties | `GetProperties()` | `type.GetProperties()` |
| Get one property | `GetProperty("Name")` | `type.GetProperty("Name")` |
| Read property value | `GetValue(obj)` | `prop.GetValue(student)` |
| Write property value | `SetValue(obj, val)` | `prop.SetValue(student, "Rahul")` |
| List all methods | `GetMethods()` | `type.GetMethods()` |
| Get one method | `GetMethod("Add")` | `type.GetMethod("Add")` |
| Call a method | `Invoke(obj, args)` | `method.Invoke(calc, new object[]{5,3})` |
| Read attributes | `GetCustomAttribute<T>()` | `prop.GetCustomAttribute<RequiredAttribute>()` |
| Create object | `Activator.CreateInstance()` | `Activator.CreateInstance(type)` |
| List constructors | `GetConstructors()` | `type.GetConstructors()` |
| List interfaces | `GetInterfaces()` | `type.GetInterfaces()` |
| Check inheritance | `IsSubclassOf()` | `type.IsSubclassOf(typeof(object))` |
| Check exact type | `GetType() == typeof()` | `obj.GetType() == typeof(Student)` |
| Check with inheritance | `is` | `obj is Student` |
| Check + cast | `is` with variable | `if (obj is Student s)` |

---

## 20. One-Line Summary

> **Reflection** = Inspecting and modifying code at runtime instead of compile time.
>
> **`typeof(Student)`** = "I KNOW it's a Student. Give me info about the Student class."
>
> **`student.GetType()`** = "I have this object. Tell me what type it ACTUALLY is."
>
> **`GetProperties()`** = "What properties does this class have?"
>
> **`GetValue(obj)`** = "Read this property's value from this object."
>
> **`SetValue(obj, val)`** = "Write this value into this property of this object."
>
> **`Invoke(obj, args)`** = "Call this method on this object with these arguments."
