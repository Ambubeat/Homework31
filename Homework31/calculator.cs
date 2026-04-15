using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter expression (e.g. 10+5-3): ");
        string input = Console.ReadLine();

        int result = 0;
        int number = 0;
        char sign = '+';

        for (int i = 0; i < input.Length; i++)
        {
            if (char.IsDigit(input[i]))
            {
                number = number * 10 + (input[i] - '0');
            }

            if (!char.IsDigit(input[i]) || i == input.Length - 1)
            {
                if (sign == '+')
                    result += number;
                else if (sign == '-')
                    result -= number;

                sign = input[i];
                number = 0;
            }
        }

        Console.WriteLine("Result: " + result);
    }
}
