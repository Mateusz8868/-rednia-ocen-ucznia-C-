using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Student Grade Point Average Calculator");

        double sum_of_grades = 0;
        Console.Write("Enter the number of ratings: ");

        if (int.TryParse(Console.ReadLine(), out int number_of_ratings))
        {
            if (number_of_ratings > 0)
            {
                for (int i = 1; i <= number_of_ratings; i++)
                {
                    Console.Write($"Enter grade nr{i}: ");
                    
                    if (double.TryParse(Console.ReadLine(), out double rate))
                    {
                        sum_of_grades += rate;
                    }
                    else
                    {
                        Console.WriteLine("Invalid grade! Please enter the grade again.");
                        i--;
                    }
                }

                double average = sum_of_grades / number_of_ratings;

                Console.WriteLine($"The average grade is: {average:F2}");

                if (average >= 3.0)
                {
                    Console.WriteLine("Congratulations! You passed the course.");
                }
                else
                {
                    Console.WriteLine("Unfortunately, the subject was not passed (average below 3.0)");
                }
            }
            else
            {
                Console.WriteLine("No ratings provided.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
   
}