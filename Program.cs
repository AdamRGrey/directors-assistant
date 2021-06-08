using System;
using Microsoft.Extensions.Configuration;

namespace directors_assistant
{
    class Program
    {
        static void Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true, true)
                .Build();
            var name = config["name"];
            Console.WriteLine($"Hello {name}!");
        }
    }
}
