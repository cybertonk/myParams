using System;

class Program
{
    static void Main(string[] args)
    {
        Random r = new Random();

        Console.Write("How many random numbers would you like to generate? ");
        int count = int.Parse(Console.ReadLine());

        int[] numbers = new int[count];

        // Fill the array with random integers
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = r.Next(1, 10); // 1–9
        }

        // Display the random numbers
        Console.WriteLine("\nRandom numbers generated:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }

        // Call Add and Multiply
        int sum = Add(numbers);
        int product = Multiply(numbers);

        Console.WriteLine($"\n\nTotal from Add method = {sum}");
        Console.WriteLine($"Product from Multiply method = {product}");
    }

    static int Add(params int[] numbers)
    {
        int total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }
        return total;
    }

    static int Multiply(params int[] numbers)
    {
        int total = 1;   // Must start at 1
        foreach (int number in numbers)
        {
            total *= number;
        }
        return total;
    }
}
