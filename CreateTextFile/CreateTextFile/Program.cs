using System;
using System.IO;

namespace CreateTextFile
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter The File Name :");
            string fileName = Console.ReadLine() + ".txt";

            Console.WriteLine("Please Enter The Desired Text To Save In The File:");
            string content = Console.ReadLine();

            File.WriteAllText(fileName, content);

            Console.WriteLine("File Created Successfully And Text Saved.");

            Console.ReadKey();
        }
    }
}
