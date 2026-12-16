using System;

namespace HelloWorld
{
    public static class Program
    {
        public static string Greeting(string name)
        {
            return $"Hello, {name}!";
        }

        public static void Main()
        {
            Console.WriteLine($"{Greeting("World")} .NET {Environment.Version}");
        }
    }
}
