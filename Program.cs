using System;

class Program
{
  static void Main(string[] args)
  {
      // Call each class
      //GradeCalculator();
      TicketPriceCalculator();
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
    Console.ReadKey();    
  }

  static void TicketPriceCalculator()
  {
    Console.WriteLine("=== Ticket Price Calculator ===");

    Console.Write("Enter your age: ");
    string input = Console.ReadLine();

    if (int.TryParse(input, out int age))
    {
        if (age < 0)
        {
            Console.WriteLine("Error: Age cannot be negative.");
        }
        else
        {
            double ticketPrice;

            if (age <= 12 || age >= 65)
            {
                ticketPrice = 7.0;
            }
            else
            {
                ticketPrice = 10.0;
            }

            Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
        }
    }
    else
    {
        Console.WriteLine("Error: Invalid input. Please enter a valid age.");
    }

    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
  }

  static void TriangleTypeIdentifier()
  {
    Console.WriteLine("=== Triangle Type Identifier ===");

    Console.Write("Enter the length of side 1: ");
    string input1 = Console.ReadLine();

    Console.Write("Enter the length of side 2: ");
    string input2 = Console.ReadLine();

    Console.Write("Enter the length of side 3: ");
    string input3 = Console.ReadLine();

    if (double.TryParse(input1, out double side1) &&
        double.TryParse(input2, out double side2) &&
        double.TryParse(input3, out double side3))
    {
        if (side1 + side2 > side3 &&
            side1 + side3 > side2 &&
            side2 + side3 > side1)
        {
            if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("This is an Equilateral triangle.");
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                Console.WriteLine("This is an Isosceles triangle.");
            }
            else
            {
                Console.WriteLine("This is a Scalene triangle.");
            }
        }
        else
        {
            Console.WriteLine("The given sides do not form a valid triangle.");
        }
    }
    else
    {
        Console.WriteLine("Error: Please enter valid numeric values for all sides.");
    }

    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
  }
}
