namespace HR.Classes
{
    class Program
    {


        // Shared list to store all employees
        static List<Employee> employees = new List<Employee>();

        /// <summary>
        /// Calculates currency exchange based on a hardcoded type.
        /// </summary>
        static void MoneyChange()
        {
            var JodMoney = 100d;
            var CurrentType = "usd";
            var ChangedMoney = 0d;

            switch (CurrentType)
            {
                case "usd":
                    ChangedMoney = JodMoney * 1.41;
                    break;

                case "euro":
                    ChangedMoney = JodMoney * 1.19;
                    break;

                case "sar":
                    ChangedMoney = JodMoney * 1.8;
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Prints the first 10 numbers of the Fibonacci sequence.
        /// Sequence: [0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
        /// </summary>
        static void FibonacciNumber()
        {
            int previous = 0, current = 1, sum = 0;

            for (int i = 0; i < 10; i++)
            {
                if (i == 0)
                {
                    Console.WriteLine($"{i + 1}- {previous}");
                }
                else
                {
                    sum = previous + current;
                    Console.WriteLine($"{i + 1}- {sum}");
                }

                previous = current;
                current = sum;
            }
        }

        /// <summary>
        /// Demonstrates the 'foreach' loop with an integer array and a string.
        /// </summary>
        static void ForEach()
        {
            int[] numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

            foreach (var item in numbers)
            {
                Console.Write(item + " / ");
            }
            Console.WriteLine();

            foreach (char character in "MY NAME IS BASHAR".Trim())
            {
                Console.Write(character + " ");
            }
        }

        /// <summary>
        /// Prints even numbers from 0 to 49.
        /// </summary>
        static void PrintEven()
        {
            int counter = 1;

            for (int i = 0; i < 50; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine($"{counter}- {i}");
                    counter++;
                }
                else
                {
                    continue;
                }
            }
        }

        //<summary> returen true if even
        public static bool IsEven(int number) => number % 2 == 0;

        //<summary>
        // Prints odd numbers from 0 to 49.
        // </summary>
        static void PrintOdd()
        {
            int counter = 1;

            for (int i = 0; i < 50; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine($"{counter}- {i}");
                }
                else
                {
                    continue;
                }
            }
        }

        /// <summary>
        /// Educational notes on C# integer types (16-bit, 32-bit, 64-bit).
        /// </summary>
        static void Numbers()
        {
            /*
             A bit is the smallest piece of data in computing—it is either a 0 or a 1.
             A 16-bit number is made of exactly 16 of these 0s and 1s.

             Because of the math of binary, 16 bits can represent 2^16
             different values, which is 65,536 possible combinations.

             In C#, the 16-bit integer is called a short (or Int16):
             
             Unsigned 16-bit (ushort): Can only hold positive numbers. It ranges from 0 to 65,535.
             Signed 16-bit (short): Can hold positive and negative numbers. It ranges from -32,768 to 32,767.
             (It splits the 65,536 combinations in half, using one bit to track if the number is positive or negative).
            */

            Int16 x; // short 16 bits
            Int32 s; // int   32 bits
            Int64 l; // long  64 bits
        }

        /// <summary>
        /// Demonstrates implicit casting, explicit casting, boxing/unboxing, and parsing.
        /// </summary>
        public static void TypeConversion()
        {
            // Implicit Conversion (Smaller to Larger)
            short x = 1000;
            int y = x;
            long z = y; // I can put a smaller type inside a larger one implicitly 

            // Explicit Conversion (Larger to Smaller)
            // You can put a larger type inside a smaller one, but on your own responsibility.
            // (Just check if the value of the larger type is smaller than the capacity of the smaller type).
            long larger = 10000;

            if (larger <= short.MaxValue)
            {
                short smaller = (short)larger; // Explicit casting
            }

            // Convert double to int
            double d = 1234.867;
            int i = (int)d; // i = 1234

            // Boxing: Convert from value datatype to reference datatype (int => object).
            // Putting the value "int" inside a box "object" container and storing it in the heap.
            int yy = 10;
            object obj = yy;

            // Unboxing is the reverse process (from reference => to value)
            int t = (int)obj;

            // Converting from string to numerical number 
            // 1) Using Parse method: int.Parse(), double.Parse()
            // Note: You should be careful using Parse and use TryParse method first to ensure it is parsable.
            string stringvalue = "120.88";

            if (double.TryParse(stringvalue, out double numdoublevalue))
            {
                // Risky without TryParse: double numdoublevalue = double.Parse(stringvalue);
            }

            if (int.TryParse(stringvalue, out int numintvalue))
            {
                // Risky without TryParse: int numintvalue = int.Parse(stringvalue);
            }
        }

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

        
        // The whole menu inside its own function
        static void RunMenu()
        {
            Dolar d = new Dolar();
            Console.WriteLine("your initial balance = " + d.Amount);

            while (true)
            {
                Console.WriteLine("\nIf you want to add click \"+\", to withdraw click \"-\", or click any other key to exit: ");
                string input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                    input = input[0].ToString();

                    switch (input)
                    {
                        case "+":
                            Console.WriteLine("how much to add to balance");
                            double addvalue = double.Parse(Console.ReadLine());
                            d.AddAmount(addvalue);
                            break;

                        case "-":
                            Console.WriteLine("how much to withdraw from balance");
                            double withdrawvalue = double.Parse(Console.ReadLine());
                            d.WithDrawAmount(withdrawvalue);
                            break;

                        default:
                            Console.WriteLine("invalid character entered");
                            return; // exits the function and ends the program
                    }
                }
                else
                {
                    Console.WriteLine("You entered nothing!");
                }
            }
        }


        //multi cast delegate simple function


         // Delegate defined INSIDE the function
             delegate void Notify();//any method to be inside this delegate must return nothing and accept no parameters
        public static void RunMulticastExample()
        {

            // Local functions to match the delegate
            void SendEmail() => Console.WriteLine("Email sent!");
            void SendSMS() => Console.WriteLine("SMS sent!");
            void LogToFile() => Console.WriteLine("Logged to file!");

            Notify notify = SendEmail;
            notify += SendSMS;
            notify += LogToFile;

            notify(); // runs all 3
        }


        static void Main(string[] args)
        {

            Stock apple = new Stock("Apple", 100m);

            apple.ChangeStockPriceBy(1.10m); // +10% -> prints GREEN
            apple.ChangeStockPriceBy(0.80m); // -20% -> prints RED      

            // RunMulticastExample();
            // RunMenu();
        }
    }
    }