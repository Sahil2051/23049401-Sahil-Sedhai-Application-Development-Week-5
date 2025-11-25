using System;

namespace week_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create account with an initial positive balance
            var account = new BankAccount("ACC-1001", 100.00);

            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Starting Balance: {account.Balance:C}");

            // deposit
            account.Deposit(50.00);
            Console.WriteLine($"After deposit: {account.Balance:C}");

            // withdraw
            account.Withdraw(30.00);
            Console.WriteLine($"Remaining balance: {account.Balance:C}");

            Console.WriteLine();

            var car = new Car("Toyota", seats: 5);
            var motorcycle = new Motorcycle("Harley-Davidson", hasSidecar: false);

            // Demonstrate reusability of base methods
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            motorcycle.Start();
            motorcycle.DisplayInfo();
            motorcycle.Stop();

            Console.WriteLine();

            // Task 3: Printer usage
            var printer = new Printer();
            printer.Print("Hello from Printer!");
            printer.Print(12345);
            printer.Print("Repeat this line", 3);

            Console.WriteLine();

            // Task 4: Teachers (inheritance and sealed/ non-virtual method demonstration)
            var nepaliTeacher = new NepaliTeacher("Sita");
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            Console.WriteLine();

            var englishTeacher = new EnglishTeacher("John");
            englishTeacher.Teaching();   // uses base implementation
            englishTeacher.SalaryInfo(); // cannot be overridden

            Console.WriteLine();

            // Task 5: Abstract Vehicle demo (uses types in week_5.Task5 to avoid name collisions)
            var abstractCar = new week_5.Task5.Car();
            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();

            Console.WriteLine();

            var abstractBike = new week_5.Task5.Bike();
            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
        }
    }

    public class Teacher
    {
        public string Name { get; set; }

        public Teacher(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Non-virtual — cannot be overridden by derived classes
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: Salary information is confidential.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public NepaliTeacher(string name) : base(name) { }

        public override void Teaching()
        {
            Console.WriteLine($"{Name} teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name) { }

        // Intentionally does not override Teaching() to demonstrate inheritance of base behavior
    }
}
