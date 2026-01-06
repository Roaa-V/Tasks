using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1 - Task 1: Even / Odd Counter");
            Console.WriteLine("2 - Task 2: Grade Validation");
            Console.WriteLine("3 - Task 3: Calculator");
            Console.WriteLine("4 - Exit");
            Console.Write("Choose an option: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Task1();
                    break;

                case 2:
                    Task2();
                    break;

                case 3:
                    Task3();
                    break;

                case 4:
                    Console.WriteLine("Bye 👋");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    // ---------------- TASK 1 ----------------
    static void Task1()
    {
        int evenCount = 0;
        int oddCount = 0;

        Console.WriteLine("\nEnter 10 numbers:");

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Number: ");
            int num = int.Parse(Console.ReadLine());

            if (num < 0)
                continue;

            if (num == 0)
                break;

            if (num % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }

        Console.WriteLine($"Even numbers: {evenCount}");
        Console.WriteLine($"Odd numbers: {oddCount}");
    }

    // ---------------- TASK 2 ----------------
    static void Task2()
    {
        int grade;

        Console.Write("\nEnter grade (0–100): ");
        grade = int.Parse(Console.ReadLine());

        while (grade < 0 || grade > 100)
        {
            Console.Write("Invalid. Enter again: ");
            grade = int.Parse(Console.ReadLine());
        }

        if (grade >= 90)
            Console.WriteLine("Grade: A");
        else if (grade >= 80)
            Console.WriteLine("Grade: B");
        else if (grade >= 70)
            Console.WriteLine("Grade: C");
        else if (grade >= 60)
            Console.WriteLine("Grade: D");
        else
            Console.WriteLine("Grade: F");
    }

    // ---------------- TASK 3 ----------------
    static void Task3()
    {
        while (true)
        {
            Console.WriteLine("\nChoose operation (+, -, *, /): ");
            string op = Console.ReadLine();

            Console.Write("First number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Second number: ");
            double num2 = double.Parse(Console.ReadLine());

            switch (op)
            {
                case "+":
                    Console.WriteLine($"Result: {num1 + num2}");
                    break;

                case "-":
                    Console.WriteLine($"Result: {num1 - num2}");
                    break;

                case "*":
                    Console.WriteLine($"Result: {num1 * num2}");
                    break;

                case "/":
                    if (num2 != 0)
                        Console.WriteLine($"Result: {num1 / num2}");
                    else
                        Console.WriteLine("Cannot divide by zero.");
                    break;

                default:
                    Console.WriteLine("Invalid operation.");
                    break;
            }

            Console.Write("Continue? (y/n): ");
            string again = Console.ReadLine();

            if (again == "n")
                break;
        }
    }
}
