using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using RestfulAPI;
using System.Net.Http;
using System.Text.Json;

//using HttpClient http = new HttpClient();
//Console.WriteLine("------------Initializing------------------------");

//HttpResponseMessage msg = await http.GetAsync("https://jsonplaceholder.typicode.com/posts/1");

//msg.EnsureSuccessStatusCode();
//var val = await msg.Content.ReadAsStringAsync();
//Console.WriteLine(val);
//Console.WriteLine("------------close------------------------");

PersonDetails person = new PersonDetails() //Class
{
    Name = "Kotasai",
    Age = 25,
    Gender = Gender.Male
};

HttpClientConcept con = new HttpClientConcept();
await con.GetJsonData();

PersonDetails1 person1 = new PersonDetails1() //Record
{
    Name = "Kotasai",
    Age = 25,
    Gender = Gender.Male
};


Console.WriteLine(person.GetType());
Console.WriteLine(person1.GetType());

Console.WriteLine(person.ToString());
Console.WriteLine(person1.ToString());

var p=System.Text.Json.JsonSerializer.Serialize(person);

var p1=System.Text.Json.JsonSerializer.Serialize(person1);

Console.WriteLine("-----------After Serializing-------------------");
Console.WriteLine(nameof(p));
Console.WriteLine(p.GetType());

Console.WriteLine(p1.GetType());

Console.WriteLine("---------------Changing to Deserialize----------------------");

var dt=System.Text.Json.JsonSerializer.Deserialize<Object>(p);
var dtp = System.Text.Json.JsonSerializer.Deserialize<PersonDetails>(p);


var dt1 = System.Text.Json.JsonSerializer.Deserialize<Object>(p1);

Console.WriteLine(dtp);
Console.WriteLine(dt);
Console.WriteLine(dt1);
Console.WriteLine(dt?.GetType());
Console.WriteLine(dt1?.GetType());



