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
    }
}
