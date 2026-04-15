using System;

class Program
{
    static void Main()
    {
        int[,] array = new int[5, 5];
        Random rand = new Random();

        int min = 101, max = -101;
        int minIndex = 0, maxIndex = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = rand.Next(-100, 101);
                Console.Write(array[i, j] + "\t");

                int index = i * 5 + j;

                if (array[i, j] < min)
                {
                    min = array[i, j];
                    minIndex = index;
                }

                if (array[i, j] > max)
                {
                    max = array[i, j];
                    maxIndex = index;
                }
            }
            Console.WriteLine();
        }

        if (minIndex > maxIndex)
        {
            int temp = minIndex;
            minIndex = maxIndex;
            maxIndex = temp;
        }

        int sum = 0;
        for (int k = minIndex + 1; k < maxIndex; k++)
        {
            int row = k / 5;
            int col = k % 5;
            sum += array[row, col];
        }

        Console.WriteLine($"\nSum between min and max: {sum}");
    }
}
