using System;

namespace week_5
{
    public abstract class ElectronicDevice
    {
        private string brand = string.Empty;
        private double price;

        public string Brand
        {
            get => brand;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Brand must be provided.", nameof(Brand));
                brand = value;
            }
        }

        public double Price
        {
            get => price;
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
                price = value;
            }
        }

        protected ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        public abstract void ShowInfo();
    }
}