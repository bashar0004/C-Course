using HR.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR
{
     class Report
    {

        /*

           Delegate in 10 seconds
               A delegate is just a variable that holds a method (instead of holding a number or text).

               public delegate bool IllegibleSales(Employee e);
               Means: "A box that can hold any method which takes an Employee and returns bool."

               So you can do:


               IllegibleSales rule = IsGreaterThanOrEqual60000;
               rule(emp); // runs IsGreaterThanOrEqual60000(emp)
               2. Multicast Delegate (Super Simple)
               A normal variable holds 1 value.
               A multicast delegate holds a list of methods.

               You add methods to the list using +=:

               csharp
               IllegibleSales rect = IsGreaterThanOrEqual60000; // list has: [Method1]
               rect += IsBetween30000And59999;                  // list has: [Method1, Method2]
               rect += IsLessThan30000;                         // list has: [Method1, Method2, Method3]
               When you call rect(emp), it runs ALL 3 methods in order.

               csharp
               rect(emp); 
               // 1. runs IsGreaterThanOrEqual60000(emp)
               // 2. runs IsBetween30000And59999(emp)
               // 3. runs IsLessThan30000(emp)

    */




        //that delegate is a variable that takes a method that takes an employee object and return boolen result
        //we use delegate when there is a method only a condition changes in it so instead of doing multiple methods
        //that are almost idintecal we just put the changing ccondition inside delegate and put it as parameter
        public delegate bool IllegibleSales(Employee e);

        public void ProcessEmployee(Employee[] employees, string title, IllegibleSales isIllegible)
        {
            Console.WriteLine(title);
            Console.WriteLine("----------------------------------------");

            foreach (var e in employees)
            {
                if (isIllegible(e))
                {
                    Console.WriteLine($" {e.fname} | {e.salary} | ${e.TotalSales}");
                }
            }
            Console.WriteLine("\n\n");
        }

       
        
        
        

        public static void RunReport()
        {

            // 1. Create the employees array
            var emps = new Employee[]
            {
        new Employee {  fname = "Reem S", salary = 1000, TotalSales = 50000},
        new Employee {  fname = "Issam A",salary = 500, TotalSales = 65000 },
        new Employee {  fname = "Suzan B",salary = 700, TotalSales = 65000 },
        new Employee {  fname = "Sara A", salary = 800, TotalSales = 40000},
        new Employee {  fname = "Salah C",salary = 900, TotalSales = 42000 },
        new Employee {  fname = "Rateb A",salary = 3444, TotalSales = 30000 },
        new Employee {  fname = "Abeer C",salary = 2000, TotalSales = 16000 },
        new Employee {  fname = "Marwan M",salary = 600, TotalSales = 15000 },
            };

            // 2. Create the report object
            var report = new Report();

            // 3. Process the employees using the delegate rules
            report.ProcessEmployee(emps, "Employees With Sales $60,000+", IsGreaterThanOrEqual60000);
            report.ProcessEmployee(emps, "Employees With Sales Between $30,000 and $60,000", IsBetween30000And59999);
            report.ProcessEmployee(emps, "Employees With Sales Less Than $30,000", IsLessThan30000);

            /*
             var report = new Report();

            report.ProcessEmployee(emps, "Employees With Sales $60,000+",  e => e.TotalSales >= 60000m);

            report.ProcessEmployee(emps, "Employees With Sales Between $30,000 and $60,000", e => e.TotalSales >= 30000m && e.TotalSales < 60000m);

            report.ProcessEmployee(emps, "Employees With Sales Less Than $30,000", e => e.TotalSales < 30000m);
             
             */



            static bool IsGreaterThanOrEqual60000(Employee e) => e.TotalSales >= 60000;
            static bool IsBetween30000And59999(Employee e) => e.TotalSales >= 30000 && e.TotalSales < 60000;
            static bool IsLessThan30000(Employee e) => e.TotalSales < 30000;


            //to send multiple conditions at once
            IllegibleSales rect =IsGreaterThanOrEqual60000;
            rect += IsBetween30000And59999;
            rect += IsLessThan30000;

            // Note: calling rect(emp) directly runs all 3, but returns only the LAST result.
            // To get every result, call the methods one by one:
            Console.WriteLine($"Rule results for {emps[0].fname}:");
            foreach (IllegibleSales rule in rect.GetInvocationList())
            {
                Console.WriteLine($" {rule(emps[0])}");
            }

           
        }
    }
}
