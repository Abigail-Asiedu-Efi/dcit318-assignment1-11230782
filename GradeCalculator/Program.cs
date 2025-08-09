using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a numerical grade (0 - 100): ");
        
        // Read input and convert to integer
        int grade;
        bool isNumber = int.TryParse(Console.ReadLine(), out grade);

        if (!isNumber || grade < 0 || grade > 100)
        {
            Console.WriteLine("Invalid input! Please enter a number between 0 and 100.");
        }
        else
        {
            string letterGrade;

            if (grade >= 90)
            {
                letterGrade = "A";
            }
            else if (grade >= 80)
            {
                letterGrade = "B";
            }
            else if (grade >= 70)
            {
                letterGrade = "C";
            }
            else if (grade >= 60)
            {
                letterGrade = "D";
            }
            else
            {
                letterGrade = "F";
            }

            Console.WriteLine($"Your grade is: {letterGrade}");
        }
    }
}
