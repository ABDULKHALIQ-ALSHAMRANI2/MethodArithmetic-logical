using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodArithmetic_logical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool bIsContinue = false;
            do
            {
                PrintMessage("Welcome to the Student Success Verification App.", '~');
                PrintMessage("Please specify the success rate\nas a number out of a percentage (%).", '=');
                double nPercentag = SuccessPercentage();

                PrintMessage("How many subjects are there? Enter a number.");
                int nNumberOfSubjects = ChekNumberOfSubject();
                PrintMessage("", '-');
                double[] nStudentGrade = StudentGrades(nNumberOfSubjects);
                double nCheck = CheckTheResult(nStudentGrade, out double nTotal);

                if (nCheck >= nPercentag)
                {
                    PrintMessage($"Student's total grades: {nTotal}", '*');
                    PrintMessage($"Completion rate: {nCheck} % - Level: {GetGradeLevel(nCheck)} ✅");
                }
                else
                {
                    PrintMessage($"Student's total grades: {nTotal}", '*');
                    PrintMessage($"Completion rate: {nCheck} % - Level: {GetGradeLevel(nCheck)} ❌");
                }

                PrintMessage("If you wish to continue, press the number 1\nor any key on the keyboard to exit.");
                bIsContinue = false;
                int nContinue;
                int.TryParse(Console.ReadLine(), out nContinue);
                if (nContinue == 1)
                {
                    bIsContinue = true;
                }
                Console.Clear();

            } while (bIsContinue);

            // Closing Message
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║    Thank you for using our app! C#Fazza++ 😏     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();

        }

        /// <summary>
        /// Prints a decorative message to the console with a specific character pattern.
        /// </summary>
        static void PrintMessage(string message, char Pattern = '-')
        {
            Console.WriteLine(new string(Pattern, 48));
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
            Console.WriteLine(new string(Pattern, 48));
        }

        /// <summary>
        /// Gets and validates the success percentage threshold from the user (0-100).
        /// </summary>
        static double SuccessPercentage()
        {
            double nPercentage;
            while (!double.TryParse(Console.ReadLine(), out nPercentage) || !(nPercentage > 0 && nPercentage <= 100))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Error: The number should be between 1 and 100.");
                Console.ResetColor();
            }
            Console.WriteLine("****");
            Console.WriteLine($"✅ The success rate will be calculated ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"   as follows: {nPercentage} %");
            Console.ResetColor();
            return nPercentage;
        }

        /// <summary>
        /// Validates that the number of subjects is between 1 and 15.
        /// </summary>
        static int ChekNumberOfSubject()
        {
            int nNumberOfSubjects = 0;
            while (!int.TryParse(Console.ReadLine(), out nNumberOfSubjects) || !(nNumberOfSubjects > 0 && nNumberOfSubjects <= 15))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Error: The number should be between 1 and 15.\nTry again");
                Console.ResetColor();
            }
            return nNumberOfSubjects;
        }

        /// <summary>
        /// Collects grades for each subject and ensures they are between 0 and 100.
        /// </summary>
        static double[] StudentGrades(int nNumSubj)
        {
            double[] nGrade = new double[nNumSubj];
            for (int i = 0; i < nNumSubj; i++)
            {
                Console.Write($"Please enter the student's grade. Subject Number: ");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write($"{i + 1} = ");
                Console.ResetColor();
                while (!double.TryParse(Console.ReadLine(), out nGrade[i]) || !(nGrade[i] >= 0 && nGrade[i] <= 100))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Error: The number should be between 0 and 100.\nTry again");
                    Console.ResetColor();
                }
            }
            return nGrade;
        }

        /// <summary>
        /// Calculates the total sum and the average of the student's grades.
        /// </summary>
        static double CheckTheResult(double[] nStudentGrade, out double nTotal)
        {
            nTotal = 0;
            for (int i = 0; i < nStudentGrade.Length; i++)
            {
                nTotal += nStudentGrade[i];
            }
            double nResult = nTotal / nStudentGrade.Length;
            return nResult;
        }

        /// <summary>
        /// Returns a string classification of the grade based on percentage.
        /// </summary>
        static string GetGradeLevel(double nScore)
        {
            if (nScore >= 90) return "Excellent ";
            if (nScore >= 75) return "Good ";
            if (nScore >= 50) return "Pass ";
            return "Fail ";
        }
    }
}