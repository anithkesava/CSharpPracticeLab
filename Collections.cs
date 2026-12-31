using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Xml.XPath;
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
            //List<int> numbers = new List<int> { 10, 10, 30, 30, 20, 40, 10, 50, 20, 20 };
            //var nums = FindDuplicateNumbers(numbers);
            //foreach (var n in nums)
            //{
            //    if (n.Value > 1)
            //        Console.WriteLine($"number: {n.Key} and its frequencies: {n.Value}");
            //}

            //FindMaximumFrequencyNumber(numbers);
            //FindTopTwoFreqNumbers(numbers);
            //var employee = AssignEmployee();
            //var department = AssignDepartment();
            //EmployeeDepartment(employee, department);
            //FindDepartmentAverageSalary(employee, department);

            //PracticeLinqProblems();

            PracticeLinqProblemsLevelIII();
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
            foreach (var q in query)
            {
                Console.WriteLine("EmployeeName: " + q.EmployeeName);
                Console.WriteLine("EmployeeSalary: " + q.EmployeeSalary);
                Console.WriteLine("DepartmentName: " + q.DepartmentName);
                Console.WriteLine("DepartmentAverageSalary: " + q.DepartmentAverageSalary);
            }

        }
        public static void FindGroupObject(List<Employee> employees, List<Department> departments)
        {
            var query = from emp in employees
                        join dep in departments
                        on emp.DepartmentId equals dep.Id
                        group emp by dep.DepartmentName into grouped
                        select new
                        {
                            DepartmentName = grouped.Key,
                            GroupObject = grouped.ToList()
                        };
            //the grouped object contains the employee model properties. 
        }
        public static void PracticeLinqProblemsLevelI()
        {
            //var numbers = Enumerable.Range(1, 20).ToList();

            //1, Group numbers by their value and display each group.
            //var query = from n in numbers
            //            group n by n into grouped
            //            select new
            //            {
            //                groupNumber = grouped.Key,
            //                nums = grouped.ToList()
            //            };
            //foreach(var g in query)
            //{
            //    Console.WriteLine("Group number: "+g.groupNumber);
            //    Console.WriteLine(string.Join(",", g.nums));
            //}

            //2, Group numbers into even and odd groups.

            //var query = from nums in numbers
            //            group nums by nums % 2 == 0 into evenNumbers
            //            select new
            //            {
            //                evenNos = evenNumbers.Key,
            //                groupObject = evenNumbers.ToList() 
            //            };
            //foreach (var q in query)
            //{
            //    if(q.evenNos)
            //        Console.WriteLine("Even numbers: "+string.Join(",", q.groupObject));
            //    else
            //        Console.WriteLine("Odd numbers: "+string.Join(",", q.groupObject));
            //}
            //how evenNumbers will be having both groups odd and even ??
            //the key - nums % 2 == 0 return two possibility either true or false so it created two groups based on that. 


            //Calculate the square of every number and return only squares greater than 500
            List<int> numbers = new List<int> { 10, 20, 10, 30, 20, 10, 40, 30, 50, 20 };
            //var squaredNumbers = numbers.Select(x => x * x).Where(x=>x>500).Distinct().ToList();
            //var query = from n in numbers
            //            group n by n * n into grouped
            //            let squareNumbers = grouped.Key
            //            where  squareNumbers > 500
            //            select new
            //            {
            //                result = squareNumbers 
            //            };

            var query = from n in numbers
                        group n by n / 3 into grouped
                        select new
                        {
                            groupByremainders = grouped.Key,
                            numbers = grouped.Average(x => x)
                        };
            //foreach(var q in query)
            //{
            //    Console.WriteLine("the remainders: "+q.groupByremainders);
            //    Console.WriteLine("the numbers: "+string.Join(",", q.numbers));
            //}

            foreach (var q in query)
            {
                Console.WriteLine("the remainders: " + q.groupByremainders);
                Console.WriteLine("the average: " + q.numbers);
            }


        }
        public static void PracticeLinqProblemsLevelII()
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5 };
            var names = new List<string> { "Rahul", "Kumar", "Arun", "Priya", "Riya", "AshokPillar" };

            //q1. Match numbers with names based on their lengths.
            //var query = from num in numbers
            //            join name in names
            //            on num equals name.Length
            //            select new
            //            {
            //                NameMatchWithNumber = name
            //            };
            //Console.WriteLine("matching names: "+ string.Join(",", query.Select(x=>x.NameMatchWithNumber)));

            //q2. Group Names based on their first character
            //var query = from name in names
            //            group name by name[0] into firstcharacter
            //            select new
            //            {
            //                FirstCharacter = firstcharacter.Key,
            //                Names = firstcharacter.Select(x => x)
            //            };
            //foreach(var result in query)
            //{
            //    Console.WriteLine("First Character: "+result.FirstCharacter);
            //    Console.WriteLine("Names: "+string.Join(",", result.Names));
            //}

            //q3. Return the names who name length is greater than average name length
            //var result = from name in names
            //             let averageNameLength = names.Average(x => x.Length)
            //             where name.Length > averageNameLength
            //             select new
            //             {
            //                 AverageNameLength = averageNameLength,
            //                 NameLengthGreaterThanAverage = name
            //             };

            ////method syntax: 
            //var query = names.Where(x => x.Length > names.Average(n => n.Length)).Select(n => n).ToList();

            //q4. group numbers by odd/even and return the count of each group. 

            //var query = from num in numbers
            //            group num by num % 2 == 0 into grouped
            //            select new
            //            {
            //                keyValue = grouped.Key ,
            //                GroupCount = grouped.Count()
            //            };
            //foreach(var q in query)
            //{
            //    if(q.keyValue)
            //        Console.WriteLine("Even number count: "+q.GroupCount);
            //    else
            //        Console.WriteLine("Odd number count: "+q.GroupCount);
            //}

            //q5. find all the pair of numbers whose sum is 6. 

            //int target = 6;
            //var query = from num1 in numbers
            //            from num2 in numbers
            //            where num1 < num2 && num1 + num2 == target
            //            select new
            //            {
            //                firstNumber = num1,
            //                secondNumber = num2
            //            };
            //foreach(var q in query)
            //{
            //    Console.WriteLine($"({q.firstNumber}, {q.secondNumber})");
            //}
            //q6. group names by length and return the group which contains more than one name. 

            var query = from name in names
                        group name by name.Length into grouped
                        where grouped.Count() > 1
                        select new
                        {
                            NameLength = grouped.Key,
                            Names = grouped.Select(n => n)
                        };
            foreach (var q in query)
            {
                Console.WriteLine($"Name length: {q.NameLength}");
                Console.WriteLine($"Names: {string.Join(",", q.Names)}");
            }
        }
        public static void PracticeLinqProblemsLevelIII()
        {
            //q1. find the top 2 distinct frequency and return all the numbers of it. 
            //var numbers = new List<int> { 2, 5, 3, 2, 8, 5, 9, 3, 2, 8, 10, 5 };
            var numbers = new List<int> { 1, 10, 100, 19, 20, 22, 32, 33, 30, 40, 4 };
            //var grouped = numbers.GroupBy(x => x);
            //var top2 = grouped.Select(x => new
            //{
            //    Key = x.Key,
            //    Value = x.Count()
            //}).OrderByDescending(x => x.Value).Select(x => x.Value).Distinct().Take(2).ToList();


            //foreach (var top in top2)
            //{
            //    var topFreqElements = grouped.Where(x => x.Count() == top).Select(x => x.Key).ToList();
            //    Console.WriteLine($"top frequency : {top}, it elements: {string.Join(",", topFreqElements)}");
            //}

            //q2. find the numbers whose frequency is greater than average frequency. 

            //var NumFreq = numbers.GroupBy(x => x).ToDictionary(x=>x.Key, x=>x.Count());
            //var averageFreq = NumFreq.Average(x => x.Value);
            //var MoreFreqThanAvg = NumFreq.Where(x => x.Value > averageFreq).Select(x => x.Key).ToList();

            //var query = from num in numbers
            //            group num by num into grouped
            //            let averageFrequency = numbers.GroupBy(x=>x).Average(x=>x.Count())
            //            where grouped.Count() > averageFrequency
            //            select new
            //            {
            //                Number = grouped.Key,
            //                Frequency = grouped.Count(),
            //                AverageFreq = averageFrequency
            //            };
            //foreach(var q in query)
            //{
            //    Console.WriteLine($"number; {q.Number}");
            //    Console.WriteLine($"Frequenct: {q.Frequency}");
            //}

            //q3. Group numbers by their first digit and find the highest number in each group.

            var query = from num in numbers
                        group num by num.ToString()[0] into grouped
                        select new
                        {
                            FirstDigit = grouped.Key,
                            HighestNumber = grouped.Max(x => x),
                            Group = grouped
                        };

            foreach(var q in query)
            {
                Console.WriteLine($"First Digit: {q.FirstDigit}");
                Console.WriteLine($"Highest Number: {q.HighestNumber}");
                Console.WriteLine($"Group: {string.Join(",", q.Group)}");
            }

        }
    }
}
