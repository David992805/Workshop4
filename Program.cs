using System;
using System.Numerics;

namespace Workshop04
{
    public class Program
    {
        public static void Main(string[] args)
        {

            // Create first student object
            Student s1 = new Student();
            s1.name = "David";
            s1.age = 24;
            s1.id = 123456;

            // Create second student object
            Student s2 = new Student();
            s2.name = "Sunayan";
            s2.age = 19;
            s2.id = 987654;

            // Display first student details
            Console.WriteLine("Student 1 Details:");
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);
            Console.WriteLine("ID: " + s1.id);
            Console.WriteLine();

            // Display second student details
            Console.WriteLine("Student 2 Details:");
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);
            Console.WriteLine("ID: " + s2.id);
            Console.WriteLine();

            // Display static field (college name)
            Console.WriteLine("College Name: " + Student.collegeName);

            // Task 2: Calculator 
            Calculator calc1 = new Calculator();
            calc1.PrintWelcome();
            Console.WriteLine("Add: " + calc1.Add(5, 3));
            Console.WriteLine("Multiply: " + calc1.Multiply(4, 2));

            Calculator calc2 = new Calculator();
            calc2.PrintWelcome();
            Console.WriteLine("Add: " + calc2.Add(10, 20));
            Console.WriteLine("Multiply with default: " + calc2.Multiply(7));
            Console.WriteLine();

            // Task 3: ParameterDemo 
            ParameterDemo pd = new ParameterDemo();
            int val = 20;
            pd.Increase(ref val);
            Console.WriteLine("After Increase: " + val);

            pd.GetFullName(out string fullname);
            Console.WriteLine("Full Name: " + fullname);

            int sum = pd.SumAll(5, 10, 15);
            Console.WriteLine("SumAll: " + sum);
            Console.WriteLine();

            // Task 4: Player
            Player p1 = new Player();
            Player p2 = new Player("David", 5, 100);

            Console.WriteLine("Player:");
            Console.WriteLine($"Default constructor object: {p1.playerName}, {p1.level}, {p1.health}");
            Console.WriteLine($"Parameterized constructor object: {p2.playerName}, {p2.level}, {p2.health}");
            Console.WriteLine();

            // Task 5: Enum & Record 
            Console.Write("Enter day: ");
            string day = Console.ReadLine();
            DayType type = (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
                           ? DayType.Weekend
                           : DayType.Weekday;
            Console.WriteLine("It is: " + type);

            Book book1 = new Book("Harry potter", "Author1", 500);
            Book book2 = book1 with { title = "Harry potter 2", price = 700 };

            Console.WriteLine("Book1: " + book1);
            var (title, author, price) = book2;
            Console.WriteLine($"Book2 Deconstructed: {title}, {author}, {price}");
            Console.WriteLine();

            //Task 6: DebugTask 
            DebugTask dt = new DebugTask();
            dt.CalculatePercentage();
            Console.WriteLine();

            // Task 7: Research 
            Console.WriteLine("Task 7 - Research is in Task7.cs (as comments).");
        }
    }
}
