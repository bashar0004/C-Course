namespace HR.Classes
{
    partial class Program
    {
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
    }
}
