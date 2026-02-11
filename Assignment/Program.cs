using System;
using System.Diagnostics;
using System.Text;

namespace CSharpAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Question01_StringPerformance();
            Question02_TicketPricing();
            Question03_SwitchExample();
            Question04_TernaryOperator();
            Question05_PasswordValidation();
            Question06_ArrayProcessing();
        }

        #region Question 01 - String vs StringBuilder
        static void Question01_StringPerformance()
        {
            Console.WriteLine("=== Question 01 ===");

            Stopwatch sw1 = Stopwatch.StartNew();
            string result = "";
            for (int i = 1; i <= 5000; i++)
            {
                result += i + ",";
            }
            sw1.Stop();

            Stopwatch sw2 = Stopwatch.StartNew();
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= 5000; i++)
            {
                sb.Append(i).Append(",");
            }
            sw2.Stop();

            Console.WriteLine($"String Time: {sw1.ElapsedMilliseconds} ms");
            Console.WriteLine($"StringBuilder Time: {sw2.ElapsedMilliseconds} ms");
            Console.WriteLine();
        }
        #endregion

        #region Question 02 - Ticket Pricing System
        static void Question02_TicketPricing()
        {
            Console.WriteLine("=== Question 02 ===");

            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter day (1-7, 6=Fri, 7=Sat): ");
            int day = int.Parse(Console.ReadLine());

            Console.Write("Student ID? (yes/no): ");
            bool isStudent = Console.ReadLine().ToLower() == "yes";

            double price = 0;
            string breakdown = "";

            if (age < 5)
            {
                price = 0;
                breakdown = "Free ticket (Age < 5)";
            }
            else if (age <= 12)
            {
                price = 30;
                breakdown = "Base price: 30 LE";
            }
            else if (age <= 59)
            {
                price = 50;
                breakdown = "Base price: 50 LE";
            }
            else
            {
                price = 25;
                breakdown = "Base price: 25 LE";
            }

            if (price > 0 && (day == 6 || day == 7))
            {
                price += 10;
                breakdown += " + Weekend surcharge (10 LE)";
            }

            if (price > 0 && isStudent)
            {
                double discount = price * 0.2;
                price -= discount;
                breakdown += $" - Student discount (20% = {discount} LE)";
            }

            Console.WriteLine(breakdown);
            Console.WriteLine($"Final Price: {price} LE");
            Console.WriteLine();
        }
        #endregion

        #region Question 03 - Switch Statement
        static void Question03_SwitchExample()
        {
            Console.WriteLine("=== Question 03 ===");

            char grade = 'A';
            string message;

            // Traditional switch
            switch (grade)
            {
                case 'A':
                    message = "Excellent";
                    break;
                case 'B':
                    message = "Very Good";
                    break;
                default:
                    message = "Unknown";
                    break;
            }

            Console.WriteLine($"Traditional Switch: {message}");

            // Switch Expression
            message = grade switch
            {
                'A' => "Excellent",
                'B' => "Very Good",
                _ => "Unknown"
            };

            Console.WriteLine($"Switch Expression: {message}");
            Console.WriteLine();
        }
        #endregion

        #region Question 04 - Ternary Operator
        static void Question04_TernaryOperator()
        {
            Console.WriteLine("=== Question 04 ===");

            int score = 65;
            string result = score >= 50 ? "Pass" : "Fail";

            Console.WriteLine($"Score: {score} => {result}");
            Console.WriteLine();
        }
        #endregion

        #region Question 05 - Password Validation
        static void Question05_PasswordValidation()
        {
            Console.WriteLine("=== Question 05 ===");

            int attempts = 0;

            do
            {
                Console.Write("Enter password: ");
                string password = Console.ReadLine();
                attempts++;

                bool hasUpper = false;
                bool hasDigit = false;
                bool hasSpace = false;

                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    if (char.IsDigit(c)) hasDigit = true;
                    if (c == ' ') hasSpace = true;
                }

                bool isValid = true;

                if (password.Length < 8)
                {
                    Console.WriteLine("❌ Minimum 8 characters");
                    isValid = false;
                }
                if (!hasUpper)
                {
                    Console.WriteLine("❌ Must contain uppercase letter");
                    isValid = false;
                }
                if (!hasDigit)
                {
                    Console.WriteLine("❌ Must contain a digit");
                    isValid = false;
                }
                if (hasSpace)
                {
                    Console.WriteLine("❌ No spaces allowed");
                    isValid = false;
                }

                if (isValid)
                {
                    Console.WriteLine("✅ Password accepted!");
                    Console.WriteLine();
                    return;
                }

            } while (attempts < 5);

            Console.WriteLine("🔒 Account locked");
            Console.WriteLine();
        }
        #endregion

        #region Question 06 - Array Processing
        static void Question06_ArrayProcessing()
        {
            Console.WriteLine("=== Question 06 ===");

            int[] scores = { 95, 82, 45, 30, 76, 88, 60, 55, 92 };

            // (a) Failing scores
            Console.WriteLine("Failing scores:");
            foreach (int s in scores)
            {
                if (s < 50)
                    Console.WriteLine(s);
            }

            // (b) First score above 90
            foreach (int s in scores)
            {
                if (s > 90)
                {
                    Console.WriteLine($"First score above 90: {s}");
                    break;
                }
            }

            // (c) Average excluding < 40
            int sum = 0, count = 0;
            foreach (int s in scores)
            {
                if (s >= 40)
                {
                    sum += s;
                    count++;
                }
            }
            Console.WriteLine($"Average (excluding <40): {sum / (double)count}");

            // (d) Grade ranges
            int A = 0, B = 0, C = 0, D = 0, F = 0;

            foreach (int s in scores)
            {
                if (s >= 90) A++;
                else if (s >= 80) B++;
                else if (s >= 70) C++;
                else if (s >= 60) D++;
                else F++;
            }

            Console.WriteLine($"A:{A} B:{B} C:{C} D:{D} F:{F}");
            Console.WriteLine();
        }
        #endregion
    }
}
