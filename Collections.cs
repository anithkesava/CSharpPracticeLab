using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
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
            //Console.WriteLine("1the second largest from the list: " + FindSecondLargest(nums));
            //var result = EmployeeSalaryAbove50K();
            //Console.WriteLine("employees salary above fivety thousand: " + string.Join(",", result));
            //GroupByDepartment();
            //HighestSalaryInDepartment();
            //var firstLetter = 'A';
            //EmployeeNameStartWith(firstLetter);
            //EmployeeAndDepartment();
            //IEnumerable<int> nums = new List<int> { 10, 20, 20, 1, 90, 23 };
            //var evenNumbers50 = Enumerable.Range(1, 50).Where(x => x % 2 == 0).ToList();

            //var _employees = AssignEmployee();
            //FindSecondHighestSalary(_employees);

            //Console.WriteLine(string.Join(",", evenNumbers50));
            List<int> numbers = new List<int> { 10, 10, 30, 30, 20, 40, 10, 50, 20, 20 };
            //var nums = FindDuplicateNumbers(numbers);
            //foreach (var n in nums)
            //{
            //    if (n.Value > 1)
            //        Console.WriteLine($"number: {n.Key} and its frequencies: {n.Value}");
            //}

            //FindMaximumFrequencyNumber(numbers);
            //FindTopTwoFreqNumbers(numbers);
            var employee = AssignEmployee();
            var department = AssignDepartment();
            //EmployeeDepartment(employee, department);

            FindDepartmentAverageSalary(employee, department);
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
            new Employee { Id = 1, Name = "Anith",  Salary = 50000, DepartmentId = 1},
            new Employee { Id = 2, Name = "Suganya",  Salary = 90000, DepartmentId = 1},
            new Employee { Id = 3, Name = "Riju",  Salary = 80000, DepartmentId = 2},
            new Employee { Id = 4, Name = "Sai", Salary = 120000, DepartmentId = 4},
            new Employee { Id = 5, Name = "Vignesh",  Salary = 150000, DepartmentId = 3},
            new Employee { Id = 6, Name = "Charan",  Salary = 32000, DepartmentId = 1},
            new Employee { Id = 7, Name = "Dany", Salary = 30000, DepartmentId = 1},
            new Employee { Id = 8, Name = "Hema Jothi", Salary = 29800, DepartmentId = 2},
            new Employee { Id = 9, Name = "Bevin",  Salary = 30000, DepartmentId=1},
            new Employee { Id = 10, Name = "Indhu",  Salary = 70000, DepartmentId=1}
            };
        }
        public static List<Department> AssignDepartment()
        {
            return new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Developer" },
                new Department { Id = 2, DepartmentName = "QA" },
                new Department { Id = 3, DepartmentName = "Lead Developer" },
                new Department { Id = 4, DepartmentName = "Lead QA" },
            };
        }
        public static List<string> EmployeeSalaryAbove50K()
        {
            var _employees = AssignEmployee();
            return _employees.Where(x => x.Salary > 50000).Select(x => x.Name).ToList();
        }
        //public static void GroupByDepartment()
        //{
        //    var _employees = AssignEmployee();
        //    var grouped = _employees.GroupBy(x => x.Department);
        //    foreach (var group in grouped)
        //    {
        //        Console.WriteLine("DepartmentName: " + group.Key);
        //        Console.WriteLine("Employees: ");
        //        foreach (var g in group)
        //        {
        //            Console.WriteLine(g.Name);
        //        }
        //    }
        //}
        //public static void HighestSalaryInDepartment()
        //{
        //    var _employees = AssignEmployee();
        //    var grouped = _employees.GroupBy(x => x.Department);
        //    foreach (var group in grouped)
        //    {
        //        //approach 1:
        //        //Console.WriteLine("Department Name: " + group.Key);
        //        //double max = group.Max(x => x.Salary);
        //        //Console.WriteLine("Maximum Salary: " + max);
        //        //var employees = group.Where(x => x.Salary == max).Select(x => x.Name).ToList();
        //        //Console.WriteLine("Employee(s) name: "+string.Join(",", employees)+"\n");
        //        //appproach 2: 
        //        var highestPaidEmployee = group.OrderByDescending(x => x.Salary).First();
        //        Console.WriteLine("DepartmentName: " + group.Key);
        //        Console.WriteLine($"HighestSalary: {highestPaidEmployee.Salary}");
        //        Console.WriteLine($"EmployeeName: {highestPaidEmployee.Name}");
        //    }
        //}
        public static void EmployeeNameStartWith(char a)
        {
            var _employees = AssignEmployee();
            var nameStartWith = _employees.Where(x => x.Name.Trim().ToLower().StartsWith(a.ToString().ToLower())).ToList();
            Console.WriteLine($"EmployeeName start with {a}");
            foreach (var list in nameStartWith)
            {
                Console.WriteLine(list.Name);
            }
        }
        public static void EmployeeAndDepartment()
        {
            var _employees = AssignEmployee();
            var _departments = AssignDepartment();
            var query = from emp in _employees
                        join d in _departments on emp.DepartmentId equals d.Id
                        select new
                        {
                            EmployeeName = emp.Name,
                            DepartmentName = d.DepartmentName
                        };
            foreach (var q in query)
            {
                Console.WriteLine("EmployeeName: " + q.EmployeeName);
                Console.WriteLine("DepartmentName: " + q.DepartmentName);
            }
        }
        public static void FindSecondHighestSalary(List<Employee> employee)
        {
            var secondHighestSal = employee
                .DistinctBy(x => x.Salary)
                .OrderByDescending(x => x.Salary)
                .Skip(1)
                .Take(1)
                .Select(x => x.Salary)
                .FirstOrDefault();
            if (employee.Any(x => x.Salary == secondHighestSal))
            {
                var emplList = employee.Where(x => x.Salary == secondHighestSal);

                foreach (var emp in emplList)
                {
                    Console.WriteLine("Second Highest Salary: " + emp.Salary);
                    Console.WriteLine("EmployeeName: " + emp.Name);
                }
            }
            else
            {
                Console.WriteLine("there is no second highest salary");
            }

        }
        public static Dictionary<int, int> FindDuplicateNumbers(List<int> nums)
        {
            return nums.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        }
        public static void FindMaximumFrequencyNumber(List<int> nums)
        {
            //if multiple number have same frequency then return all of them.
            var maxFreq = nums.GroupBy(x => x).Max(x => x.Count());

            var num = nums.GroupBy(x => x).Where(x => x.Count() == maxFreq).Select(x => x.Key).ToList();
            Console.WriteLine("Numbers: " + string.Join(",", num));
            Console.WriteLine("Maximum Frequency: " + maxFreq);
        }
        public static void FindTopTwoFreqNumbers(List<int> nums)
        {
            var grouped = nums.GroupBy(x => x);
            int topfreq = grouped.Max(x => x.Count());
            int secondtopfreq = grouped.OrderByDescending(x => x.Count()).DistinctBy(x => x.Count()).Select(x => x.Count()).Skip(1).Take(1).FirstOrDefault();

            var list = grouped.Where(x => x.Count() == topfreq || x.Count() == secondtopfreq).Select(x => x.Key).ToList();
            Console.WriteLine("the top two frequency elements are: " + string.Join(",", list));
        }
        public static void EmployeeDepartment(List<Employee> employees, List<Department> departments)
        {
            var empDept = from emp in employees
                          join dept in departments on emp.DepartmentId equals dept.Id
                          select new
                          {
                              EmployeeName = emp.Name,
                              DepartmentName = dept.DepartmentName,
                              Salary = emp.Salary
                          };
            foreach (var q in empDept)
            {
                Console.WriteLine("EmployeeName: " + q.EmployeeName);
                Console.WriteLine("DepartmentName: " + q.DepartmentName);
                Console.WriteLine("\n");
            }


        }

        public static void FindDepartmentAverageSalary(List<Employee> employees, List<Department> departments)
        {
            var query = from emp in employees
                        join dep in departments
                        on emp.DepartmentId equals dep.Id
                        group emp by dep.DepartmentName into grouped
                        let averageSalary = grouped.Average(x => x.Salary)
                        from e in grouped
                        where e.Salary > averageSalary
                        select new
                        {
                            EmployeeName = e.Name,
                            EmployeeSalary = e.Salary,
                            DepartmentName = grouped.Key,
                            DepartmentAverageSalary = averageSalary
                        };
            foreach(var q in query)
            {
                Console.WriteLine("EmployeeName: "+q.EmployeeName);
                Console.WriteLine("EmployeeSalary: "+q.EmployeeSalary);
                Console.WriteLine("DepartmentName: "+q.DepartmentName);
                Console.WriteLine("DepartmentAverageSalary: "+q.DepartmentAverageSalary);
            }
                       
        }

    }
}
