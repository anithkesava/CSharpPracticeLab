using System;
using System.Linq;
using System.Collections.Generic;


//namespace Abstraction
//{
//    public class Processor
//    {
//        public static void Main()
//        {
//            //Payment credit = new CreditCardPayments();
//            //credit.Pay();
//            //credit.ProcessingXML(credit.GetType().Name);

//            Payment debit = new DebitCardPayments();
//            ////debit.Pay();
//            //debit.ProcessingXML(debit.GetType().Name);

//            Console.ReadLine();
//        }
//    }
//    public abstract class Payment
//    {
//        public abstract void Pay();

//        public void ProcessingXML(string paymentType)
//        {
//            Console.WriteLine($"Processing an {paymentType} Payment");
//        }
//        public Payment()
//        {
//            Console.WriteLine($"{this.GetType().Name} invokes this constructor");
//        }
//    }
//    public class CreditCardPayments : Payment
//    {
//        public override void Pay()
//        {
//            Console.WriteLine("CreditCard Payment Logic");
//        }
//    }
//    public class DebitCardPayments : Payment
//    {
//        public override void Pay()
//        {
//            Console.WriteLine("DebitCard Payment Logic");
//        }
//    }
//}

//namespace Interface
//{

//    public class Processor
//    {
//        public static void Main()
//        {
//            //for credit card payment: 
//            IPayment credit = new CreditCardPayment();
//            credit.Pay();

//            //for debit card payment: 
//            IPayment debit = new DebitCardPayment();
//            debit.Pay();

//            Console.ReadLine();
//        }
//    }
//    public interface IPayment
//    {
//        void Pay();
//        abstract int Balance();
//        abstract double CreditAmount { get; set; }

//    }
//    public class CreditCardPayment : IPayment
//    {
//        public double CreditAmount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

//        public int Balance()
//        {
//            throw new NotImplementedException();
//        }

//        public void Pay()
//        {
//            Console.WriteLine("logic implentation for CreditCardPayments.");
//        }
//    }
//    public class DebitCardPayment : IPayment
//    {
//        public double CreditAmount { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

//        public int Balance()
//        {
//            throw new NotImplementedException();
//        }

//        public void Pay()
//        {
//            Console.WriteLine("logic implentation for DebitCardPayments.");
//        }
//    }
//}


namespace Constructors
{
    public class Industry
    {
        public static void NOMain()
        {
            Parent obj = new Child();
            obj.Display();
            Console.ReadLine();
        }
    }

    class Parent
    {
        public void Display()
        {
            Console.WriteLine("Parent");
        }
    }
    class Child : Parent
    {
        public new void Display()
        {
            Console.WriteLine("Child");
        }
    }
    public class Vehicle
    {
        public static string VehicleType = "Four Wheeler";
        private Vehicle()
        {
            Console.WriteLine("Private constructor");
        }
        static Vehicle()
        {
            Console.WriteLine($"Static constructor called");
        }


    }
    public class Car
    {
        public Car(string name)
        {
            Console.WriteLine($"Car brand: {name}");
        }
    }

}

