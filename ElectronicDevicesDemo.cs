using System;

namespace week_5
{
    public class Smartphone : ElectronicDevice
    {
        public string OperatingSystem { get; }

        public Smartphone(string brand, double price, string operatingSystem)
            : base(brand, price)
        {
            OperatingSystem = string.IsNullOrWhiteSpace(operatingSystem) ? "Unknown OS" : operatingSystem;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"{Brand} Smartphone - OS: {OperatingSystem}, Price: {Price:C}");
        }
    }

    public class Laptop : ElectronicDevice
    {
        public int RamGb { get; }

        public Laptop(string brand, double price, int ramGb)
            : base(brand, price)
        {
            if (ramGb <= 0) throw new ArgumentOutOfRangeException(nameof(ramGb), "RAM must be greater than zero.");
            RamGb = ramGb;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"{Brand} Laptop - RAM: {RamGb}GB, Price: {Price:C}");
        }
    }
}