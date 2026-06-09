using System;

namespace DisplayStaticInformationAbout_a_Book
{
    class Program
    {
        static void Main(string[] args)
        {
            const string BookTitle = "C# Language Training";
            const string Author = "Abolfazl";
            const double Price = 120_000;

            Console.WriteLine("The Title Of The Book : " + BookTitle);
            Console.WriteLine("the Author : " + Author);
            Console.WriteLine("Price : " + Price + " Toman");

            Console.ReadKey();
        }
    }
}
