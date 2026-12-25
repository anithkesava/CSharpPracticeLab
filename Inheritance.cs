using System;
using System.Linq;
using System.Collections.Generic;


namespace MultiLevel_Inheritance
{
    //public class Employee
    //{

    //}
    //public class Developer : Employee
    //{

    //}
    //public class DotnetDeveloper : Developer
    //{

    //}
}

namespace Hierarchihal_Inheritance
{
    public class Developer
    {

    }
    public class DotnetDeveloper : Developer
    {

    }
    public class JavaDeveloper : Developer
    {

    }
    public class KotlinDeveloper : Developer
    {

    }
}

namespace Multiple_Inheritance
{
    public class Animal
    {
        public  void MakeSound()
        {
            Console.WriteLine("Animal makes Sounds");
        }        
    }
    public class Dog : Animal
    {
        public void DogSound()
        {
            Console.WriteLine("Dog makes Sounds");
        }
    }    
}