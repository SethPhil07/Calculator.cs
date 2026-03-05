using System;

namespace Calculator
{
    class Program
    {
        static void Main(string [] args)
        {
            bool isRunning;

            while (isRunning = true)
            {
            Console.WriteLine("Welcome to the calculator program, please insert your first digit: ");
            int a = int.Parse(Console.ReadLine());

            Console.Clear();
            Console.WriteLine("Please insert your second digit:");
            int b = int.Parse(Console.ReadLine());

            Console.Clear();
            Console.WriteLine("PLease choose an operater to insert into your digits: +, -, *, /");
            char sign = Console.ReadLine()[0];

            if(sign == '+')
            {
                Console.WriteLine(a + b);
                isRunning = true;
            }

            else if(sign == '-')
            {
                Console.WriteLine(a - b);
                isRunning = true;
            }

            else if(sign == '*')
            {
                Console.WriteLine(a * b);
                isRunning = true;
            }

            else if(sign == '/')
            {
                Console.WriteLine(a / b);
                isRunning = true;
            }
            }
        }
    }
}
