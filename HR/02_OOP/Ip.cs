using System;
using System.Collections.Generic;
using System.Text;

namespace HR.Classes
{
     class Ip
    {

        private int[] segments = new int[4];

        // segment 1-255
        public Ip(int segment1, int segment2, int segment3, int segment4)
        {
            segments[0] = segment1;
            segments[1] = segment2;
            segments[2] = segment3;
            segments[3] = segment4;
        }



        //That is an Indexer. It lets an object act like an array,
        //so you can use square brackets [ ] directly on the IP object.
        //Instead of writing a method like ip.GetSegment(0), you just write ip[0].
        //It is shorter and looks like a normal array, even though IP is a custom class.
        public int this[int index] 
        {
            get
            {
                return segments[index];
            } 
            set

            { 
                segments[index] = value; 
                
            }
        }

        public Ip(string IPAddress) // 123.124.125.126
        {
            var segs = IPAddress.Split('.');

            for (int i = 0; i < segs.Length; i++)
            {
                if (int.TryParse(segs[i], out int number))
                {
                    segments[i] = number; // valid number
                }
                else
                {
                    segments[i] = 0; // invalid input → fallback to 0
                }
            }
        }


        public string Address => string.Join(".", segments);
        /*
                 public string Address
        {
            get
            {
                return string.Join(".", segments);
            }

        }
         
        */


        /*
         If it were an auto-property (public string Address { get; set; }), the compiler would secretly create a hidden backing field.
    
        But because Address uses => string.Join(".", segments), it doesn't need to store anything—it just reads from segments 
        and returns a new string. So there is zero backing field.
         
         */


    }
}
