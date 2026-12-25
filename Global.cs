using Multiple_Inheritance;
using System.Text.RegularExpressions;
using System.Transactions;
namespace CSharpPracticeLab
{
    public class Global
    {
        public static void NotMain(string[] args)
        {
            //StudentResultManagement();
            //Test();

            //var nums = new int[] { 1, 2, 3, 3, 4, 5, 6, 1, 0 }; //duplicates {1, 3}; 
            //int[] result = DSA.FindDuplicatesByUsingHashSet(nums);
            //Console.WriteLine("The Repeated numbers are : "+string.Join(", ", result));

            //var nums = new int[] { 1, 1, 2, 3, 4, 3, 0 };
            //var result = DSA.RemoveDuplicates(nums);
            //Console.WriteLine("Non repeated numbers: " + string.Join(",", result));

            //var array = new int[] { 1, 2, 3, 0};
            //Console.WriteLine("IsArrayDuplicated: "+DSA.IsArrayDuplicated(array));

            //var array1 = new int[] { 1, 2, 2, 3, 4 };
            //var array2 = new int[] { 2, 2, 4, 5, 6 };

            //var result = DSA.IntersectionOfTwo(array1, array2);
            //Console.WriteLine("the Intersection numbers are: "+string.Join(",", result));

            //int[] nums1 = { 1, 2, 3, 4 };
            //int[] nums2 = { 1, 2, 3, 5 };

            //var result = DSA.IsBothSameArray(nums1, nums2);
            //Console.WriteLine("Is Both array Same: "+result);

            //var nums = new int[] { 10, 5, 3, 4, 3, 5, 6 };
            //int result = DSA.FirstRepeatedOccurrence(nums);
            //Console.WriteLine("The First Repeated Number : "+result);

            //int number = 19;
            //DSA.IsHappyNumber(number);

            //string name = "JOHN";
            //Console.WriteLine("the reversed string: "+ DSA.ReverseString(name));

            //var array = new int[] { 98, 2, 12, 54, 0, 1 };
            //var result = DSA.ReverseArray(array);
            //Console.WriteLine("ReversedArray: "+string.Join(",", result));

            //var arr = new int[] { 1, 2, 3, 4, 1 };
            //int number = 10;
            //Console.WriteLine($"The indices of the number {number} are: {string.Join(", ", DSA.FindIndexOfElement(number,arr))}"); 

            //var arr = new int[] { 1, 1, 2, 2, 3 };
            //DSA.IsUniqueNumberHasDistinctFrequency(arr);

            //class and object
            //Car car1 = new Car();
            //car1.Speed = 100;

            //Car car2 = car1;
            //car2.Speed = 200;

            //Console.WriteLine(car1.Speed);
            //Console.WriteLine(car2.Speed);


            Animal animal = new Dog();
            Dog dog = (Dog)animal;
            
            Console.ReadLine();
        }

        public static int ReadMark(string prompt)
        {
            Console.Write(prompt);
            bool isMarkValid = int.TryParse(Console.ReadLine(), out int mark);

            if (!isMarkValid)
            {
                Console.WriteLine($"\nEnter a valid numeric value");
                return ReadMark(prompt);
            }

            if (ValidateMarks(mark))
                return mark;
            else
            {
                return ReadMark(prompt);
            }
        }
        public static void StudentResultManagement()
        {
            Console.Write("Enter Student Name: ");
            var studentName = Console.ReadLine();
            var validatename = ValidateStudentName(studentName ?? string.Empty);
            if (validatename)
            {
                try
                {
                    var mark1 = ReadMark("Enter Mark1: ");
                    var mark2 = ReadMark("Enter Mark2: ");
                    var mark3 = ReadMark("Enter Mark3: ");
                    var mark4 = ReadMark("Enter Mark4: ");

                    Console.WriteLine("\n");
                    Console.WriteLine("------ RESULT ------");
                    Console.WriteLine($"StudentName: {studentName?.ToUpper()}");
                    Console.WriteLine($"TotalMark: {CalculateTotalMarks(mark1, mark2, mark3, mark4)}");
                    Console.WriteLine($"AverageMark: {CalculateAverageMark(mark1, mark2, mark3, mark4, 4)}");
                    Console.WriteLine($"Result: {FinalResult(mark1, mark2, mark3, mark4)}");
                }
                catch (FormatException forEx)
                {
                    Console.WriteLine("Exception occurs while parsing. Please enter numeric values " + forEx.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unhandled Exception: " + ex.Message);
                }
            }
            else
            {
                StudentResultManagement();
            }
        }
        public static bool ValidateStudentName(string studentname)
        {
            if (string.IsNullOrWhiteSpace(studentname))
            {
                Console.WriteLine($"StudentName should not be Empty");
                return false;
            }
            string pattern = @"^[A-Za-z ]+$";
            var isalphabets = Regex.IsMatch(studentname, pattern);
            if (!isalphabets)
            {
                Console.WriteLine($"StudentName should not contains any digits or special characters");
                return false;
            }
            return true;
        }
        public static bool ValidateMarks(int mark)
        {
            if (mark > 100)
            {
                Console.WriteLine("Individual Subjects Mark Cannot be more than 100");
                return false;
            }
            if (mark < 0)
            {
                Console.WriteLine($"Invalid Mark. Mark should be non negative values");
                return false;
            }
            return true;
        }
        public static double CalculateTotalMarks(int mark1, int mark2, int mark3, int mark4)
        {
            return mark1 + mark2 + mark3 + mark4;
        }
        public static double CalculateAverageMark(int mark1, int mark2, int mark3, int mark4, int totalSubjectCount)
        {
            return (mark1 + mark2 + mark3 + mark4) / totalSubjectCount;
        }
        public static string FinalResult(int mark1, int mark2, int mark3, int mark4)
        {
            if (mark1 >= 35 && mark2 >= 35 && mark3 >= 35)
            {
                return "PASS";
            }
            return "FAIL";
        }

        public static void Test()
        {
            //boxing and unboxing

            //boxing
            int number = 90;
            object obj = number;

            //unboxing
            int result = (int)obj;
        }
    }
}
