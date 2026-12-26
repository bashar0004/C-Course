namespace HR.Classes
{
    /*
       ENUM = a type with a fixed list of named numbers.
       Months : normal enum, one value at a time.
       Days   : [Flags] enum, one variable can hold several days.
       Used by CheckIfWeekEndDay() in Date.cs
    */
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
