using System;

namespace DisplayTheNumberOfWords
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter a Text : ");
            string input = Console.ReadLine();

            int wordCount = input.Split(' ').Length;

            Console.WriteLine("Number Of Words: " + wordCount);

            Console.ReadKey();
        }
    }
}
