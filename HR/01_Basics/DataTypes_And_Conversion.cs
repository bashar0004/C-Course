namespace HR.Classes
{
    partial class Program
    {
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
    }
}
