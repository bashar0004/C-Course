namespace HR.Classes
{
    partial class Program
    {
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
    }
}
