using System;

namespace StudentResultsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Prompt for student name
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            // Get marks using method with validation
            int mark1 = GetValidMark("Enter mark for Subject 1: ");
            int mark2 = GetValidMark("Enter mark for Subject 2: ");
            int mark3 = GetValidMark("Enter mark for Subject 3: ");

            // Calculate total and average
            int total = CalculateTotal(mark1, mark2, mark3);
            double average = CalculateAverage(total, 3);

            // Determine result
            string result = (average >= 50) ? "PASS" : "FAIL";

            // Display results
            Console.WriteLine("\n===== STUDENT RESULTS =====");
            Console.WriteLine($"Student Name: {studentName}");
            Console.WriteLine($"Total Marks: {total}");
            Console.WriteLine($"Average Marks: {average:F1}");
            Console.WriteLine($"Result: {result}");
            Console.WriteLine($"Result Issued At: {DateTime.Now}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Method to validate numeric input
        static int GetValidMark(string message)
        {
            int mark;
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (int.TryParse(input, out mark) && mark >= 0 && mark <= 100)
                {
                    return mark;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
                }
            }
        }

        // Method to calculate total
        static int CalculateTotal(int m1, int m2, int m3)
        {
            return m1 + m2 + m3;
        }

        // Method to calculate average
        static double CalculateAverage(int total, int numberOfSubjects)
        {
            return (double)total / numberOfSubjects;
        }
    }
}