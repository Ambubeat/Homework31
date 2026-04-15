using System;

class Program
{
    static void Main()
    {
        int[] A = new int[5];
        double[,] B = new double[3, 4];
        Random rand = new Random();

        Console.WriteLine("Enter 5 numbers for array A:");
        for (int i = 0; i < A.Length; i++)
        {
            A[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                B[i, j] = rand.Next(-10, 11);
            }
        }

        Console.WriteLine("\nArray A:");
        foreach (int x in A)
            Console.Write(x + " ");

        Console.WriteLine("\n\nArray B:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write(B[i, j] + "\t");
            }
            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;
        int sumEvenA = 0;
        double sumOddColumnsB = 0;

        foreach (int x in A)
        {
            if (x > max) max = x;
            if (x < min) min = x;
            sum += x;
            product *= x;
            if (x % 2 == 0)
                sumEvenA += x;
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (B[i, j] > max) max = B[i, j];
                if (B[i, j] < min) min = B[i, j];
                sum += B[i, j];
                product *= B[i, j];
                if (j % 2 != 0)
                    sumOddColumnsB += B[i, j];
            }
        }

        Console.WriteLine($"\n\nMaximum: {max}");
        Console.WriteLine($"Minimum: {min}");
        Console.WriteLine($"Total sum: {sum}");
        Console.WriteLine($"Total product: {product}");
        Console.WriteLine($"Sum of even elements in A: {sumEvenA}");
        Console.WriteLine($"Sum of odd columns in B: {sumOddColumnsB}");
    }
}
