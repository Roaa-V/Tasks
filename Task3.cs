using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- DAY 3 MENU ---");
            Console.WriteLine("1 - 3x3 User Array (Task 1)");
            Console.WriteLine("2 - 4x4 Predefined Array Sums (Task 2)");
            Console.WriteLine("3 - 5x5 Random Array Min/Max (Task 3)");
            Console.WriteLine("4 - Jagged Array 3 Rows User Input (Task 4)");
            Console.WriteLine("5 - User-defined Jagged Array (Task 5)");
            Console.WriteLine("6 - Jagged Array Random Sum Rows (Task 6)");
            Console.WriteLine("7 - List<int> 5 Numbers (Task 7)");
            Console.WriteLine("8 - List<string> Student Names Sorted (Task 8)");
            Console.WriteLine("9 - List<int> Dynamic Input Stats (Task 9)");
            Console.WriteLine("10 - Exit");
            Console.Write("Choose an option: ");

            int option = int.Parse(Console.ReadLine());
            switch (option)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                case 7: Task7(); break;
                case 8: Task8(); break;
                case 9: Task9(); break;
                case 10: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    // -------------------- TASK 1 --------------------
    static void Task1()
    {
        int[,] array = new int[3, 3];

        Console.WriteLine("\nEnter 9 numbers for 3x3 array:");
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Element [{i},{j}]: ");
                array[i, j] = int.Parse(Console.ReadLine());
            }

        Console.WriteLine("\n3x3 Array:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write(array[i, j] + "\t");
            Console.WriteLine();
        }
    }

    // -------------------- TASK 2 --------------------
    static void Task2()
    {
        int[,] array = {
            {1,2,3,4},
            {5,6,7,8},
            {9,10,11,12},
            {13,14,15,16}
        };

        Console.WriteLine("\n4x4 Predefined Array:");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
                Console.Write(array[i, j] + "\t");
            Console.WriteLine();
        }

        Console.WriteLine("\nRow sums:");
        for (int i = 0; i < 4; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < 4; j++) rowSum += array[i, j];
            Console.WriteLine($"Row {i}: {rowSum}");
        }

        Console.WriteLine("\nColumn sums:");
        for (int j = 0; j < 4; j++)
        {
            int colSum = 0;
            for (int i = 0; i < 4; i++) colSum += array[i, j];
            Console.WriteLine($"Column {j}: {colSum}");
        }
    }

    // -------------------- TASK 3 --------------------
    static void Task3()
    {
        Random rand = new Random();
        int[,] array = new int[5, 5];

        Console.WriteLine("\n5x5 Random Array (1-50):");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = rand.Next(1, 51);
                Console.Write(array[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nLargest in each row:");
        for (int i = 0; i < 5; i++)
        {
            int max = array[i, 0];
            for (int j = 1; j < 5; j++)
                if (array[i, j] > max) max = array[i, j];
            Console.WriteLine($"Row {i}: {max}");
        }

        Console.WriteLine("\nSmallest in each column:");
        for (int j = 0; j < 5; j++)
        {
            int min = array[0, j];
            for (int i = 1; i < 5; i++)
                if (array[i, j] < min) min = array[i, j];
            Console.WriteLine($"Column {j}: {min}");
        }
    }

    // -------------------- TASK 4 --------------------
    static void Task4()
    {
        int[][] jagged = new int[3][];
        jagged[0] = new int[2];
        jagged[1] = new int[3];
        jagged[2] = new int[4];

        Console.WriteLine("\nFill Jagged Array 3 Rows (2,3,4 elements):");
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write($"Element [{i}][{j}]: ");
                jagged[i][j] = int.Parse(Console.ReadLine());
            }

        Console.WriteLine("\nJagged Array:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
                Console.Write(jagged[i][j] + "\t");
            Console.WriteLine();
        }
    }

    // -------------------- TASK 5 --------------------
    static void Task5()
    {
        Console.Write("Enter number of rows for jagged array: ");
        int rows = int.Parse(Console.ReadLine());

        int[][] jagged = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            Console.Write($"Enter length of row {i}: ");
            int len = int.Parse(Console.ReadLine());
            jagged[i] = new int[len];
        }

        Console.WriteLine("Enter elements:");
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write($"Element [{i}][{j}]: ");
                jagged[i][j] = int.Parse(Console.ReadLine());
            }

        Console.WriteLine("\nJagged Array:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
                Console.Write(jagged[i][j] + "\t");
            Console.WriteLine();
        }
    }

    // -------------------- TASK 6 --------------------
    static void Task6()
    {
        Random rand = new Random();
        int[][] jagged = new int[5][];
        for (int i = 0; i < 5; i++)
        {
            jagged[i] = new int[i + 1]; // row length = row number + 1
        }

        int[] rowSums = new int[5];

        Console.WriteLine("\nJagged Array with Random Numbers (1-100):");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
            {
                jagged[i][j] = rand.Next(1, 101);
                Console.Write(jagged[i][j] + "\t");
                rowSums[i] += jagged[i][j];
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nSum of each row:");
        for (int i = 0; i < 5; i++)
            Console.WriteLine($"Row {i}: {rowSums[i]}");
    }

    // -------------------- TASK 7 --------------------
    static void Task7()
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("\nEnter 5 numbers:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Number {i + 1}: ");
            numbers.Add(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("List Elements:");
        foreach (var n in numbers)
            Console.WriteLine(n);
    }

    // -------------------- TASK 8 --------------------
    static void Task8()
    {
        List<string> names = new List<string>();
        Console.WriteLine("\nEnter 5 student names:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Name {i + 1}: ");
            names.Add(Console.ReadLine());
        }

        names.Sort();

        Console.WriteLine("\nNames Sorted Alphabetically:");
        foreach (var n in names)
            Console.WriteLine(n);
    }

    // -------------------- TASK 9 --------------------
    static void Task9()
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("\nEnter numbers (-1 to stop):");

        while (true)
        {
            Console.Write("Number: ");
            int num = int.Parse(Console.ReadLine());
            if (num == -1) break;
            numbers.Add(num);
        }

        Console.WriteLine("\nAll Numbers:");
        foreach (var n in numbers)
            Console.WriteLine(n);

        double average = numbers.Count > 0 ? (double)numbers.Sum() / numbers.Count : 0;
        int max = numbers.Count > 0 ? numbers.Max() : 0;
        int min = numbers.Count > 0 ? numbers.Min() : 0;

        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Largest: {max}");
        Console.WriteLine($"Smallest: {min}");

        numbers.Sort();
        Console.WriteLine("Sorted List (Ascending):");
        foreach (var n in numbers)
            Console.WriteLine(n);
    }
}
