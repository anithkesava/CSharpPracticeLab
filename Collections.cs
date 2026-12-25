using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace CSharpPracticeLab
{
    public class Collections
    {

        public static void Main()
        {
            //var nums = new List<int> { 0, 1, 2, 3, 4, 4, 5, 2, 1 };
            //Console.WriteLine("The Duplicate Numbers from the list: " + string.Join(",", FindDuplicates(nums)));
            //var employees = new List<string> { "Anil","Rahul","Kumar","Anil","Vijay","Rahul","Arun"};
            //Console.WriteLine("duplicated employees: "+string.Join(",", FindDuplicateEmployeeByLinq(employees)));

            //var nums = new List<int> { 0, 1, 2, 3, 2, 4, 5, 6, 1, 0 };
            //var result = FindDuplicates(nums);
            //Console.WriteLine("duplicate numbers: "+string.Join(",", result));

            //var result = RemoveDuplicatesByLinq(nums);
            //Console.WriteLine(string.Join(",", result));

            //var result = RemoveDuplicateNumber(nums);
            //Console.WriteLine("the non repeated numbers :"+string.Join(",", result));

            //var result = RemoveDuplicates(nums);
            //Console.WriteLine("non repeated numbers: "+string.Join(",", result));

            //Console.WriteLine("the second largest from the list: " + FindSecondLargestByLinq(nums));
            //var nums = new int[] { 0, 1, 2, 3, 2, 4, 5, 6, 1, 0 };
            //Console.WriteLine("the second largest from the list: " + FindSecondLargest(nums));

            //var result = EmployeeSalaryAbove50K();
            //Console.WriteLine("employees salary above fivety thousand: " + string.Join(",", result));

            //GroupByDepartment();
            HighestSalaryInDepartment();
            Console.ReadLine();
        }
        public static List<int> FindDuplicatesByLinq(List<int> nums)
        {
            return nums.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
        }
        public static List<string> FindDuplicateEmployeeByLinq(List<string> employees)
        {
            return employees.GroupBy(x => x.Trim().ToUpper()).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
        }
        public static List<int> FindDuplicates(List<int> nums)
        {
            var hash = new HashSet<int>();
            var duplicates = new HashSet<int>();

            foreach (var num in nums)
            {
                if (!hash.Add(num))
                    duplicates.Add(num);
            }
            return duplicates.ToList();
        }
        public static List<int> RemoveDuplicatesByLinq(List<int> nums)
        {
            return nums.Distinct().ToList();
        }
        public static List<int> RemoveDuplicateNumberByLinq(List<int> nums)
        {
            return nums.GroupBy(x => x).Where(x => x.Count() == 1).Select(x => x.Key).ToList();
        }
        public static List<int> RemoveDuplicates(List<int> nums)
        {
            var dih = new Dictionary<int, int>();

            foreach (var n in nums)
            {
                if (!dih.ContainsKey(n))
                    dih[n] = 1;
                else
                    dih[n]++;
            }
            return dih.Where(x => x.Value == 1).Select(x => x.Key).ToList();
        }
        public static int FindSecondLargestByLinq(List<int> nums)
        {
            if (nums.Distinct().ToList().Count == 1)
                return nums[0];
            return nums.Distinct().OrderByDescending(x => x).ToList()[1];
        }
        public static int FindSecondLargest(int[] array)
        {
            int largest = int.MinValue;
            int secondLargest = int.MinValue;

            foreach (int arr in array)
            {
                if (arr > largest)
                {
                    secondLargest = largest;
                    largest = arr;
                }
                else if (arr > secondLargest && arr < largest)
                {
                    secondLargest = arr;
                }
            }
            return secondLargest;
        }
        public static List<Employee> AssignEmployee()
        {
            return new List<Employee>
            {
            new Employee { Id = 1, Name = "Anith", Department = "Developer", Salary = 50000},
            new Employee { Id = 2, Name = "Suganya", Department = "Developer", Salary = 90000},
            new Employee { Id = 3, Name = "Riju", Department = "QA", Salary = 80000},
            new Employee { Id = 4, Name = "Sai", Department = "Lead QA", Salary = 120000},
            new Employee { Id = 5, Name = "Vignesh", Department = "Lead Developer", Salary = 150000},
            new Employee { Id = 6, Name = "Charan", Department = "Developer", Salary = 32000},
            new Employee { Id = 7, Name = "Dany", Department = "Developer", Salary = 30000},
            new Employee { Id = 8, Name = "Hema Jothi", Department = "QA", Salary = 29800},
            new Employee { Id = 9, Name = "Bevin", Department = "Developer", Salary = 30000},
            new Employee { Id = 10, Name = "Indhu", Department = "Developer", Salary = 70000},
            new Employee { Id = 11, Name = "Chandini", Department = "Developer", Salary = 90000}
            };


        }
        public static List<string> EmployeeSalaryAbove50K()
        {
            var _employees = AssignEmployee();
            return _employees.Where(x => x.Salary > 50000).Select(x => x.Name).ToList();
        }

        public static void GroupByDepartment()
        {
            var _employees = AssignEmployee();

            var grouped = _employees.GroupBy(x => x.Department);
            foreach (var group in grouped)
            {
                Console.WriteLine("DepartmentName: " + group.Key);
                Console.WriteLine("Employees: ");
                foreach (var g in group)
                {
                    Console.WriteLine(g.Name);
                }
            }
        }
        public static void HighestSalaryInDepartment()
        {
            var _employees = AssignEmployee();
            var grouped = _employees.GroupBy(x => x.Department);
            foreach (var group in grouped)
            {
                //approach 1:
                //Console.WriteLine("Department Name: " + group.Key);
                //double max = group.Max(x => x.Salary);
                //Console.WriteLine("Maximum Salary: " + max);
                //var employees = group.Where(x => x.Salary == max).Select(x => x.Name).ToList();
                //Console.WriteLine("Employee(s) name: "+string.Join(",", employees)+"\n");

                //appproach 2: 
                var highestPaidEmployee = group.OrderByDescending(x => x.Salary).First();
                Console.WriteLine("DepartmentName: "+group.Key);
                Console.WriteLine($"HighestSalary: {highestPaidEmployee.Salary}");
                Console.WriteLine($"EmployeeName: {highestPaidEmployee.Name}");

            }
        }
    }
}
