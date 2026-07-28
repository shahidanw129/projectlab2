using System;

namespace EmployeePayroll
{
    // Base Class
    class Employee
    {
        protected int empId;
        protected string empName;
        protected double basicSalary;

        public virtual void AcceptEmployeeDetails()
        {
            Console.Write("Enter Employee ID : ");
            empId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name : ");
            empName = Console.ReadLine();

            Console.Write("Enter Basic Salary : ");
            basicSalary = Convert.ToDouble(Console.ReadLine());
        }

        public virtual double CalculateSalary()
        {
            return basicSalary;
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine("\nEMPLOYEE PAYROLL SYSTEM");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Employee ID   : " + empId);
            Console.WriteLine("Employee Name : " + empName);
            Console.WriteLine("Basic Salary  : " + basicSalary);
        }
    }

    // Full Time Employee
    class FullTimeEmployee : Employee
    {
        double hra, da, netSalary;

        public override double CalculateSalary()
        {
            hra = basicSalary * 0.20;
            da = basicSalary * 0.10;
            netSalary = basicSalary + hra + da;
            return netSalary;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("HRA (20%)     : " + hra);
            Console.WriteLine("DA (10%)      : " + da);
            Console.WriteLine("Net Salary    : " + netSalary);
        }
    }

    // Part Time Employee
    class PartTimeEmployee : Employee
    {
        double netSalary;

        public override double CalculateSalary()
        {
            netSalary = basicSalary;
            return netSalary;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Net Salary    : " + netSalary);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select Employee Type");
            Console.WriteLine("1. Full-Time Employee");
            Console.WriteLine("2. Part-Time Employee");

            Console.Write("Enter Your Choice : ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Employee emp;

            switch (choice)
            {
                case 1:
                    emp = new FullTimeEmployee();
                    break;

                case 2:
                    emp = new PartTimeEmployee();
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    return;
            }

            Console.WriteLine("\nEMPLOYEE PAYROLL SYSTEM\n");

            emp.AcceptEmployeeDetails();
            emp.CalculateSalary();
            emp.DisplayDetails();

            Console.ReadKey();
        }
    }
}