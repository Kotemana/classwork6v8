namespace Mechanoids.Cars
{
    public class Car
    {
        public Car()
        {
        }
        //constructor
        public Car(string? make, string? model, int year, string? color, decimal price)
        {
            Make = make;
            Model = model;
            Year = year;
            Color = color;
            Price = price;
        }

        
public string? Make
        {
            get { return _make; }
            set
            {
                if (value != null && !CarsLibrary.AvailiableMakes.Contains(value))
                {
                    throw new ArgumentException($"The make '{value}' is not available in the list of allowed makes.");
                }
                _make = value;
            }
        }
        private string? _make;


        public string? Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public Engine? Engine { get; set; }

        public virtual void Report()
        {
            Console.WriteLine($"Car Details: {Year} {Make} {Model}, Color: {Color}, Price: ${Price}");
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
