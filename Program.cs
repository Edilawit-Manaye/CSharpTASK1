using System;
using System.Collections.Generic;
using System.Linq;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Variables and Data Types to store basic data
            Console.WriteLine("=== Student Grade Calculator ===");
            
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine() ?? "Unknown Student";

            int numberOfSubjects = 0;
            bool validSubjectCount = false;       

            // 2. Loop and Conditional to ensure a valid number of subjects
            while (!validSubjectCount)
            {
                Console.Write("Enter the number of subjects you have taken: ");
                if (int.TryParse(Console.ReadLine(), out numberOfSubjects) && numberOfSubjects > 0)
                {
                    validSubjectCount = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a positive number.");
                }
            }

            // 3. Utilize Collections (Dictionary) to store subject names and grades
            Dictionary<string, double> reportCard = new Dictionary<string, double>();

            // 4. Implement loops to handle multiple subjects
            for (int i = 0; i < numberOfSubjects; i++)
            {
                Console.Write($"\nEnter name for subject #{i + 1}: ");
                string subjectName = Console.ReadLine() ?? $"Subject {i + 1}";

                double grade = -1;
                // 5. Use conditional statements to validate grade range
                while (grade < 0 || grade > 100)
                {
                    Console.Write($"Enter grade for {subjectName} (0-100): ");
                    string input = Console.ReadLine();

                    if (double.TryParse(input, out grade) && grade >= 0 && grade <= 100)
                    {
                        reportCard.Add(subjectName, grade);
                    }
                    else
                    {
                        Console.WriteLine("Error: Grade must be a numeric value between 0 and 100.");
                        grade = -1; // Reset to keep loop running
                    }
                }
            }

            // 6. Display results using String Interpolation
            Console.WriteLine("\n================================");
            Console.WriteLine($"Student Name: {studentName}");
            Console.WriteLine("================================");
            Console.WriteLine("Individual Subject Grades:");

            foreach (var entry in reportCard)
            {
                Console.WriteLine($"- {entry.Key}: {entry.Value:F2}");
            }

            // 7. Define and use a method to calculate the average
            double averageGrade = CalculateAverage(reportCard.Values.ToList());

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Calculated Average Grade: {averageGrade:F2}");
            Console.WriteLine("================================");
            
            // Wait for user to see results
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Method to calculate the average grade based on a list of numeric grades.
        /// </summary>
        public static double CalculateAverage(List<double> grades)
        {
            if (grades.Count == 0) return 0;
            
            double sum = 0;
            foreach (double grade in grades)
            {
                sum += grade;
            }
            return sum / grades.Count;
        }
    }
}