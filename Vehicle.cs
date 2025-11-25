using System;

namespace week_5
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public double Speed { get; protected set; }

        public Vehicle(string brand, double speed = 0)
        {
            Brand = brand ?? throw new ArgumentNullException(nameof(brand));
            Speed = speed;
        }

        public virtual void Start()
        {
            // simple behavior for demo purposes
            Speed = Math.Max(Speed, 10);
            Console.WriteLine($"{Brand} started. Speed = {Speed} km/h.");
        }

        public virtual void Stop()
        {
            Speed = 0;
            Console.WriteLine($"{Brand} stopped.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public Car(string brand, int seats, double speed = 0) : base(brand, speed)
        {
            if (seats <= 0) throw new ArgumentOutOfRangeException(nameof(seats), "Seats must be greater than zero.");
            Seats = seats;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Motorcycle(string brand, bool hasSidecar, double speed = 0) : base(brand, speed)
        {
            HasSidecar = hasSidecar;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Has sidecar: {HasSidecar}");
        }
    }
}