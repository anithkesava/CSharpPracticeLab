using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CSharpPracticeLab
{
    public class Student
    {
        public int StudentID { get; set; }        
        public string StudentName { get; set; }
        public List<Mark> Marks { get; set; }
        public double Total { get; set; }
        public double Average { get; set; }
        public string Result { get; set; }
    }
}
