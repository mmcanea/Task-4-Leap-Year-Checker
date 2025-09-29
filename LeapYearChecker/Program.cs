using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Please enter a Year:");
        string input = Console.ReadLine();
        int number;

        // Validate input
        if (!int.TryParse(input, out number))
        {
            Console.WriteLine("Invalid input. Please enter a valid year (in digit format).");
            return;
        }

        // Determine number category
        string category;
        if (number %4 == 0)
        {
            category = "A Leap Year!";
        }
       
        else
        {
            category = "Not a Leap Year.";
        }

        // Print result
        Console.WriteLine("This is a " + category);
    }
}