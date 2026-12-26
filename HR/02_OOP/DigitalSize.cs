using System;
using System.Collections.Generic;
using System.Text;

namespace HR
{
    /*
       STRUCT from zero

       A struct groups related data and methods in one type, like a class.
       The big difference:
         struct => VALUE type     : assigning it makes a COPY
         class  => REFERENCE type : assigning it shares the SAME object

       Use a struct for small, simple values (size, date, point, money).

       HOW TO USE INSIDE MAIN:
           DigitalSize size = new DigitalSize(8192);  // 8192 bits
           Console.WriteLine(size.KB);                // 1 KB
           size = size.AddKB(1);                      // keep the returned value!
           Console.WriteLine(size.KB);                // 2 KB
    */
    internal struct DigitalSize
    {
        // Constructor: receives the starting size in bits
        public DigitalSize(long bit)
        {
            this._bit = bit;
        }

        // The only stored data: the size in bits. All other units are calculated from it.
        private long _bit;

        // How many bits are in each unit (const = never changes)
        private const long bitsInBit = 1;
        private const long bitsInByte = 8;
        private const long bitsInKB = bitsInByte * 1024;
        private const long bitsInMB = bitsInKB * 1024;
        private const long bitsInGB = bitsInMB * 1024;
        private const long bitsInTB = bitsInGB * 1024;

        // Read-only properties: convert the bits to text in each unit.
        // long / long drops the fraction, e.g. 1.9 KB shows as "1 KB".
        // N0 = thousands separators, no decimal places.
        public string Bit => $"{(_bit / bitsInBit):N0} Bit";
        public string Byte => $"{(_bit / bitsInByte):N0} Byte";
        public string KB => $"{(_bit / bitsInKB):N0} KB";
        public string MB => $"{(_bit / bitsInMB):N0} MB";
        public string GB => $"{(_bit / bitsInGB):N0} GB";
        public string TB => $"{(_bit / bitsInTB):N0} TB";

        // Public method to add Bits
        public DigitalSize AddBit(long bit)
        {
            return Add(bit, bitsInBit);
        }

        // Public method to add Bytes
        public DigitalSize AddByte(long bit)
        {
            return Add(bit, bitsInByte);
        }

        // Public method to add Kilobytes
        public DigitalSize AddKB(long bit)
        {
            return Add(bit, bitsInKB);
        }

        // Public method to add Megabytes
        public DigitalSize AddMB(long bit)
        {
            return Add(bit, bitsInMB);
        }

        // Public method to add Gigabytes
        public DigitalSize AddGB(long bit)
        {
            return Add(bit, bitsInGB);
        }

        // Public method to add Terabytes
        public DigitalSize AddTB(long bit)
        {
            return Add(bit, bitsInTB);
        }

        // Private helper method used by all Add... methods above.
        // It does not change this struct: it returns a NEW one (current bits + added bits).
        private DigitalSize Add(long value, long scale)
        {
            return new DigitalSize(_bit + value * scale);
        }
    }
}
