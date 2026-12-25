namespace HR.Classes
{
    partial class Program
    {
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
