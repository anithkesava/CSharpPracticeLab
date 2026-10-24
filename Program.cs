using System.Text.RegularExpressions;
using System.Transactions;

namespace CSharpPracticeLab
{
    public class Program
    {
        public static void Main(string[] args)
        {


            StudentResultManagement();
            Console.ReadLine();
        }

        public static void StudentResultManagement()
        {
            Console.Write("Enter Student Name: ");
            var studentName = Console.ReadLine();
            var validatename = ValidateStudentName(studentName);
            if (validatename == "Valid")
            {
                try
                {
                    Console.Write("\nEnter mark 1: ");
                    var mark1 = int.Parse(Console.ReadLine());

                    Console.Write("\nEnter mark 2: ");
                    var mark2 = int.Parse(Console.ReadLine());

                    Console.Write("\nEnter mark 3: ");
                    var mark3 = int.Parse(Console.ReadLine());
                    
                    if(!ValidateMarks(mark1, mark2, mark3))
                    {
                        return;
                    }

                    Console.WriteLine("\n");
                    Console.WriteLine("------ RESULT ------");
                    Console.WriteLine($"StudentName: {studentName}");
                    Console.WriteLine($"TotalMark: {CalculateTotalMarks(mark1, mark2, mark3)}");
                    Console.WriteLine($"AverageMark: {CalculateAverageMark(mark1, mark2, mark3, 3)}");
                    Console.WriteLine($"Result: {FinalResult(mark1, mark2, mark3)}");

                }
                catch(FormatException forEx)
                {
                    Console.WriteLine("Exception occurs while parsing. Please enter numeric values "+forEx.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unhandled Exception: "+ex.Message);
                }
            }
            else
            {
                Console.WriteLine($"{validatename}");
            }
            

        }
        public static string ValidateStudentName(string studentname)
        {
            if (string.IsNullOrWhiteSpace(studentname))
                return $"StudentName should not be Empty";
            string pattern = @"[0-9!@#$%^&*]";
            var isnonalphabets = Regex.IsMatch(studentname, pattern);
            if (isnonalphabets)
                return $"StudentName should not contains any digits or special characters";
            return "Valid";
        }
        public static bool ValidateMarks(int mark1, int mark2, int mark3)
        {
            if(mark1 > 100 ||mark2 >100 || mark3 > 100)
            {
                Console.WriteLine("Individual Subjects Mark Cannot be more than 100");
                return false;
            }
            if(mark1 < 0 || mark2 < 0 || mark3 < 0)
            {
                Console.WriteLine($"Invalid Mark. Mark should be non negative values");
                return false;
            }
            return true;
        }            
        public static double CalculateTotalMarks(int mark1, int mark2, int mark3)
        {
            return mark1 + mark2 + mark3;
        }
        public static double CalculateAverageMark(int mark1, int mark2, int mark3, int totalSubjectCount)
        {
            return (mark1 + mark2 + mark3) / totalSubjectCount;
        }
        public static string FinalResult(int mark1, int mark2, int mark3)
        {
            if(mark1 > 35 && mark2 > 35 && mark3 > 35)
            {
                return "PASS";
            }
            return "FAIL";
        }
    }
}
