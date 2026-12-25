using System;
using System.Collections.Generic;
using System.Text;

namespace HR
{
    public class Stock
    {
        // 1. Define the delegate
        public delegate void StockPriceChangeHandler(Stock stock, decimal oldPrice);

        // 2. Declare the event
        public event StockPriceChangeHandler? OnPriceChanged;

        private string name;
        private decimal price;

        public string Name => this.name;

        public decimal Price
        {
            get => this.price;
            set => this.price = value;
        }

        // 3. Constructor
        public Stock(string stockName, decimal initialPrice)
        {
            this.name = stockName;
            this.price = initialPrice;

            // 4. Subscribe methods to the event
            OnPriceChanged += SendNotification;
            OnPriceChanged += LogPriceChange;
        }

        // 5. Subscriber method 1
        private void SendNotification(Stock stock, decimal oldPrice)
        {
            // Choose color: Green if price went up, Red if it went down
            if (stock.Price > oldPrice)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else if (stock.Price < oldPrice)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine(
                $"{stock.Name}: Price changed from {oldPrice} to {stock.Price}"
            );

            // Reset color back to default
            Console.ResetColor();
        }

        // 6. Subscriber method 2
        private void LogPriceChange(Stock stock, decimal oldPrice)
        {
            Console.WriteLine($"[LOG] {stock.Name} price was updated.");
        }

        // 7. Change price and raise the event
        public void ChangeStockPriceBy(decimal percent)
        {
            decimal oldPrice = this.price;

            this.price = Math.Round(this.price * percent, 2);

            // 8. Notify all subscribers
            OnPriceChanged?.Invoke(this, oldPrice);
        }
    }
}