using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace HR.Classes
{
    /*
    Employee e1 = new Employee();
    e1.wage = 10;
    e1.loggedhoures = 5;

    Employee e2 = new Employee();
    e2.wage = 20;
    e2.loggedhoures = 3;

    e1.CalculateSalary();  // inside the method, `this` == e1 → 10 * 5 = 50
    e2.CalculateSalary();  // inside the method, `this` == e2 → 20 * 3 = 60
     
    */

    public class Employee
    {
        // Static field shared by all Employee instances (tax rate = 3%)
        public static double TAX = 0.03;

        // Instance fields
        public string fname;
        public string lname;
        public double wage;
        public double loggedhoures;
        public double salary;
        public double netsalary;
        public int age;
        public double TotalSales { get; set; }

        public Employee()
        {

        }

        // Static list holding all Employee objects
        public static List<Employee> AllPeople = new();


        //************** METHODS ****************

        // Calculate salary = wage * logged hours.
        // No parameters needed: it uses the fields of the object that called it (this).
        public double CalculateSalary()
            => this.wage * this.loggedhoures;//(this) is the object that called the function

        //************************************************************************************

        // Calculate net salary = salary - (salary * TAX).
        // Takes the Employee by "ref": the method receives the caller's variable itself, not a copy of it.
        public double CalculateNetSalary(ref Employee emp)
            => emp.salary - (emp.salary * Employee.TAX);

        //************************************************************************************

        // Method signature (name + parameter types + parameter count + order) must differ
        // between two methods. Multiple methods with the same name but different parameters
        // = overloading (a form of polymorphism).

        //************************************************************************************

        // "out" = the parameter has no value yet and is passed by reference.
        /*
         
         The out keyword lets a method send a value back to the caller through a parameter — even though the method returns void.

        The caller passes a variable without giving it a value first.

        The method must assign a value to that out parameter before it finishes.

        After the call, the caller's variable holds the new value.

         */
        public void DoSomthing(out int age)
        {
            age = 18; // must assign an initial value
        }

        //************************************************************************************

        // Returns a readable string representation of the employee.
        public override string ToString()
        {
            return $"First Name: {fname}\n" +
                   $"Last Name: {lname}\n" +
                   $"age:{age}\n" +
                   $"Wage: {wage}\n" +
                   $"Logged Hours: {loggedhoures}\n" +
                   $"Net Salary: {netsalary}\n";
        }

        //************************************************************************************

        //an object is flagged to be destroyed when the end of it's scope is reached
        //who does this action is called a finalizer or a destructor
        ~Employee()
        {
            Console.WriteLine("this is the employees's finalizer or a destructor ");

        }

        //************************************************************************************

        /*   static void Main(string[] args)
      {
          CreateEmployee();   // <-- Employee is created AND goes out of scope inside this method

          // 2. Print memory BEFORE collection
          Console.WriteLine($"Memory used Before Collection: {GC.GetTotalMemory(false):N0}");

          // 3. Force the Garbage Collector to run
          GC.Collect();

          // 4. Print memory AFTER collection
          Console.WriteLine($"Memory used after collection: {GC.GetTotalMemory(true):N0}");

          Console.ReadLine();
      }*/

        //************************************************************************************

    }
}