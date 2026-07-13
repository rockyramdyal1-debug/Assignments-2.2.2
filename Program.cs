using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose an operation:");
        Console.WriteLine("1. Add 2 integers");
        Console.WriteLine("2. Add 3 decimals");
        Console.WriteLine("3. Multiply 2 floats");
        Console.WriteLine("4. Multiply 3 floats");
        Console.Write("Enter your choice (1-4): ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Enter first integer: ");
                int i1 = int.Parse(Console.ReadLine());
                Console.Write("Enter second integer: ");
                int i2 = int.Parse(Console.ReadLine());
                Console.WriteLine($"Result: {CustomMaths.Add(i1, i2)}");
                break;

            case "2":
                Console.Write("Enter first decimal: ");
                decimal d1 = decimal.Parse(Console.ReadLine());
                Console.Write("Enter second decimal: ");
                decimal d2 = decimal.Parse(Console.ReadLine());
                Console.Write("Enter third decimal: ");
                decimal d3 = decimal.Parse(Console.ReadLine());
                Console.WriteLine($"Result: {CustomMaths.Add(d1, d2, d3)}");
                break;

            case "3":
                Console.Write("Enter first float: ");
                float f1 = float.Parse(Console.ReadLine());
                Console.Write("Enter second float: ");
                float f2 = float.Parse(Console.ReadLine());
                Console.WriteLine($"Result: {CustomMaths.Multiply(f1, f2)}");
                break;

            case "4":
                Console.Write("Enter first float: ");
                float fl1 = float.Parse(Console.ReadLine());
                Console.Write("Enter second float: ");
                float fl2 = float.Parse(Console.ReadLine());
                Console.Write("Enter third float: ");
                float fl3 = float.Parse(Console.ReadLine());
                Console.WriteLine($"Result: {CustomMaths.Multiply(fl1, fl2, fl3)}");
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}

public static class CustomMaths
{
    // a. Add two integers
    public static int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // b. Add three decimals
    public static decimal Add(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }

    // c. Multiply two floats
    public static float Multiply(float num1, float num2)
    {
        return num1 * num2;
    }

    // d. Multiply three floats
    public static float Multiply(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}

