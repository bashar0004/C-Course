namespace HR.Classes
{
    partial class Program
    {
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
                    counter++;
                }
                else
                {
                    continue;
                }
            }
        }
    }
}
