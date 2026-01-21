using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mechanoids.Cars
{
    public class Truck : Car
    {
        public Truck() : base()
        {
        }

        public Truck(string? make, string? model, int year, string? color, decimal price) 
            : base(make, model, year, color, price)
        {
            
        }
        public int VanCapacity { get; set; }

        public override void Report()
        {
            Console.WriteLine($"Truck Details: {Year} {Make} {Model}, Color: {Color}, Price: ${Price}, Van Capacity: {VanCapacity} kg");
            if (Engine != null)
            {
                Engine.Report();
            }
            else
            {
                Console.WriteLine("Engine Details: Not specified");
            }
        }
    }
}
