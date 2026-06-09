using System;

namespace DisplayDateAfter7Days
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime futureDate = DateTime.Now.AddDays(7);
            Console.WriteLine("Date 7 Days Later : " + futureDate.ToString("yyyy/MM/dd"));
            Console.ReadKey();
        }
    }
}
