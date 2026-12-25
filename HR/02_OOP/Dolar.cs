using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace HR.Classes
{
    public class Dolar
    {
        private double _amount; // back field
        private string _country; // back field
        private int _year; // back field


        public int Year => this._year;  // Year is a Read-Only Property (get method without a set method)

        public string Country
        {
            get => _country;
            set => _country = value; // ✅ valid! shortcut for { _country = value; }
        }

        // a (property) same as getters and setters
        public double Amount
        {
            get
            {
                return this._amount;
            }
            private set // if public the client side could just do Dolar.Amount = value
            {
                this._amount = ProccessValue(value);
            }
        }


        public void SetAmount(double value)
        {
            this.Amount = value;
        }




        public Dolar(double value)
        {
            this._amount = ProccessValue(value);
        }

        public Dolar() : this(100.00)
        {
        }

        // same code in multiple places = make it a function to apply dry rule
        // the validation must be in the callee class not on the client side
        private double ProccessValue(double value) => value <= 0 ? 0 : Math.Round(value);

        public void AddAmount(double AddValue)
        {
            this.SetAmount(this.Amount + AddValue);
            Console.WriteLine("your balance after addition = " + this.Amount);
        }

        public void WithDrawAmount(double WithDrawValue)
        {
            this.SetAmount(this.Amount - WithDrawValue);
            Console.WriteLine("your balance after withdraw = " + this.Amount);
        }


        // USAGE:
        //we can overload the behaviour of any operator
        // This overloaded '+' or '-' or '<' or '>' operator allows you to add two Dolar objects together.
        // It sums their Amount values and returns a new Dolar instance containing the result.
        // Use this when you want to combine two monetary values represented as Dolar objects,
        // e.g., total = price1 + price2;
        public static Dolar operator +(Dolar d1, Dolar d2)
        {
            var x = d1.Amount + d2.Amount;
            return new Dolar(x);

            // HOW TO USE INSIDE MAIN:
            // Create two Dolar objects, add them with the '+' operator, and store the result.
            //
            // Example:
            // Dolar d1 = new Dolar(10);
            // Dolar d2 = new Dolar(5);
            // Dolar total = d1 + d2;   // calls the overloaded '+' operator or d1-d2 calls overloaded '-'
            // Console.WriteLine(total.Amount); 
        }
    }
}