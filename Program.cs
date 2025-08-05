using System;

class Program
{
    static void Main(string[] args)
    {
        // Call each class
        GradeCalculator();
        // TicketPriceCalculator();
        // TriangleTypeIdentifier();
    }

    static void GradeCalculator()
    {
      Console.WriteLine("=== Grade Calculator ===");

      Console.Write("Enter your numerical grade (0-100): ");
      string input = Console.ReadLine();
      
      if (int.TryParse(input, out int grade))
      {
          if (grade >= 0 && grade <= 100)
          {
              string letterGrade;

              if (grade >= 90)
                  letterGrade = "A";
              else if (grade >= 80)
                  letterGrade = "B";
              else if (grade >= 70)
                  letterGrade = "C";
              else if (grade >= 60)
                  letterGrade = "D";
              else
                  letterGrade = "F";

              Console.WriteLine($"Your letter grade is: {letterGrade}");
          }
          else
          {
              Console.WriteLine("Error: Grade must be between 0 and 100.");
          }
      }
      else
      {
          Console.WriteLine("Error: Invalid input. Please enter a valid number.");
      }

      Console.WriteLine("Press any key to exit...");
      Console.ReadKey();    }
}
