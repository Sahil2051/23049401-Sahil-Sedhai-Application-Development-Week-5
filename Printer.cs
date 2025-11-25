using System;

namespace week_5
{
    public class Printer
    {
        public void Print(string message)
        {
            if (message is null) throw new ArgumentNullException(nameof(message));
            Console.WriteLine(message);
        }

        public void Print(int number)
        {
            Console.WriteLine(number);
        }

        public void Print(string message, int count)
        {
            if (message is null) throw new ArgumentNullException(nameof(message));
            if (count <= 0) throw new ArgumentOutOfRangeException(nameof(count), "Count must be greater than zero.");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }
}