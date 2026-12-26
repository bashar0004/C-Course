using System.Collections.Generic;
using System.Text;
using System;

namespace HR.Classes
{
    using System;
    using System.Threading.Channels;

    public class Date
    {

        // 0,   1,   2,   3,   4,   5,   6,   7,   8,   9,  10,  11,  12
        private static readonly int[] DaysToMonth365 = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        private static readonly int[] DaysToMonth366 = { 0, 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        private  int day;
        private int month;
        private int year;

        // 1. Constructor with day, month, and year
        public Date(int day, int month, int year)
        {
            var isLeap = year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);

            if (year >= 1 && year <= 9999 && month >= 1 && month <= 12)
            {
                int[] days = isLeap ? DaysToMonth366 : DaysToMonth365;
                if (day >= 1 && day <= days[month])
                {
                    this.day = day;
                    this.month = month;
                    this.year = year;
                }
                else
                {
                    this.day = 01;
                    this.month = 01;
                    this.year = 01;
                }
            }
            else
            {
                this.day = 01;
                this.month = 01;
                this.year = 01;
            }
        }

        // 2. Overloaded constructor: month and year only (day defaults to 1)
        public Date(int month, int year) : this(1, month, year)
        {
        }

        // 3. Overloaded constructor: year only (month and day default to 1)
        public Date(int year) : this(1, 1, year)
        {
        }

        // 4. Overloaded constructor: no parameters (defaults to 01/01/0001)
        public Date() : this(1, 1, 1)
        {
        }

        public override string ToString()
        {
            return $"{day:D2}/{month:D2}/{year:D4}";
        }


        public void CheckIfWeekEndDay()
        {
            // 1. Ask the user to enter a day
            Console.Write("Enter a day of the week (e.g., Monday, Saturday): ");
            string? input = Console.ReadLine();

            

            // 2. Try to convert the string into the DAY enum (ignores case: "monday" = "MONDAY")
            if (Enum.TryParse(input, ignoreCase: true, out Days chosenDay))
            {

                // 3. Make sure the user didn't enter an invalid number like 999 or a combined name
                // Check that the parsed value is actually a valid single day defined in the enum


               //typeof(Days) = which enum to search in; chosenDay = the value to search for.
                if (Enum.IsDefined(typeof(Days), chosenDay) && chosenDay != Days.NONE)
                {

                    // 4. Check if the day is part of WEEKEND using HasFlag
                    if (chosenDay.HasFlag(Days.WeekEnd))
                    {
                        Console.WriteLine($"{chosenDay} is a WEEKEND day! 🎉");
                    }
                    else
                    {
                        Console.WriteLine($"{chosenDay} is a business day (not weekend). 💼");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid day! Please enter a valid single day name (Monday - Sunday).");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! That is not a recognized day name.");
            }
        }

    }


    public enum Months
    {
        Jan = 1,
        Feb,//2
        Mar,//3
        Apr,//4
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec

        //     Console.WriteLine((int)Months.Apr)=4
        //     Console.WriteLine(Months.Apr)=Apr






    }

    [Flags]
    enum Days
    {
        NONE = 0b_000_0000,
        MONDAY = 0b_0000_0001, // 1 (that is the binary representation)
        TUESDAY = 0b_0000_0010, // 2
        WEDNESDAY = 0b_0000_0100, // 4
        THURSDAY = 0b_0000_1000, // 8
        FRIDAY = 0b_0001_0000, // 16
        SATURDAY = 0b_0010_0000, // 32
        SUNDAY = 0b_0100_0000,  // 64
        WorkDays = SUNDAY | MONDAY | TUESDAY,
        WeekEnd = FRIDAY | SATURDAY,
        OverTime = WEDNESDAY | THURSDAY

     /*
      * WHY?
  * We want to combine multiple days into ONE variable
  * without confusing combinations with individual days.
  *
  * | (Bitwise OR) combines multiple days:
  * MONDAY | TUESDAY = 3
  *
  * & (Bitwise AND) checks whether a specific day
  * is included in the combination.
  *
  * IMPORTANT:
  * |  = Combines values (bits).
  * || = Logical OR (true/false conditions).
  *
  * [Flags] tells C# this enum supports combinations
  * of multiple values.
  */

     



    }

   

}
