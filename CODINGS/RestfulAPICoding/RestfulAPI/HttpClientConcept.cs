using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RestfulAPI
{
    class  HttpClientConcept
    {
         public  async Task GetJsonData()
        {
            using HttpClient http = new HttpClient();
            Console.WriteLine("------------Initializing------------------------");

            HttpResponseMessage msg = await http.GetAsync("https://jsonplaceholder.typicode.com/posts/1");

            msg.EnsureSuccessStatusCode();
           var val=await msg.Content.ReadAsStringAsync();
            Console.WriteLine(val);
        }
    }
}
