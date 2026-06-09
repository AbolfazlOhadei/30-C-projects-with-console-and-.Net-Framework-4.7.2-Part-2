using System;

namespace DisplayTextWithoutSpaces
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter a text : ");
            string input = Console.ReadLine();

            Console.WriteLine(input.Replace(" ", ""));

            Console.ReadKey();
        }
    }
}
