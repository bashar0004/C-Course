namespace HR.Classes
{
    partial class Program
    {
        // Shared list to store all employees
        static List<Employee> employees = new List<Employee>();

        public static void EmployeeInfo(ref Employee emp)
        {

            // Prompt the user to enter the employee's first name and store it
            Console.WriteLine("Employee first name ?");
            emp.fname = Console.ReadLine();

            // Prompt the user to enter the employee's last name and store it
            Console.WriteLine("Employee last name ?");
            emp.lname = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Employee's age");
                if (int.TryParse(Console.ReadLine(), out emp.age))
                {
                    // Valid input — break out of the loop
                    break;
                }

                // Invalid input — show error and loop again
                Console.WriteLine("invalid age");
            }

            // Prompt the user to enter the employee's wage and parse it as a double
            Console.WriteLine("Employee's wage ?");
            emp.wage = double.Parse(Console.ReadLine());

            // Prompt the user to enter the employee's logged hours and parse it as a double
            Console.WriteLine("Employee's loggedhoures ?");
            emp.loggedhoures = double.Parse(Console.ReadLine());
            // Calculate the employee's salary using the CalculateSalary method
            emp.salary = emp.CalculateSalary();

            // Calculate the employee's net salary after applying tax
            emp.netsalary = emp.CalculateNetSalary(ref emp);

        }

        public static void AddEmployeeObj()
        {
            // Create a new Employee object
            // <type> <objname> = new <type>();
            Employee e1 = new Employee();

            EmployeeInfo(ref e1);



            // Add employee object to the list
            employees.Add(e1);

            // Confirm that the employee was added successfully
            Console.WriteLine("\nEmployee added successfully!");

            /*  AddEmployeeObj();

            // Display all employees
            Console.WriteLine("\n===== ALL EMPLOYEES =====");
            foreach (Employee emp in employees)
            {
                Console.WriteLine(emp);
            }*/
        }

        
    }
}
