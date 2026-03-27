using System.Diagnostics.CodeAnalysis;

namespace Arrays_Drake_Boswell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a whole number for the array size.");
            // Convert the user input to an integer and store it
            int arraySize = Convert.ToInt32(Console.ReadLine());
            // Create an array of integers with the size set by the user
            int[] numbers = new int[arraySize];
            int sum = 0;
            // Use a for loop to iterate through the array
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Enter a whole number to add to the array.");
                // Convert the user input to an integer and store it in the current index of the array
                numbers[i] = Convert.ToInt32(Console.ReadLine());
                // Add the current number to the sum variable
                sum += numbers[i];

            }

            Console.WriteLine($"The sum of the array is {sum}.");
            // Sort the array in ascending order
            Array.Sort(numbers);

            Console.WriteLine("These numbers are from the array.");
            // Use a foreach loop to iterate through the array and print each number
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}