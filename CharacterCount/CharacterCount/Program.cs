using System;

namespace CharacterCount
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter Your Text : ");
            string input = Console.ReadLine();

            int CharCount = input.Length;

            Console.WriteLine("Number Of Characters : " + CharCount);

            Console.ReadKey();
        }
    }
}
