namespace Mechanoids.Cars
{
    public class Engine
    {
        public Engine()
        {
        }
        //constructor
        public Engine(EngineType type, int horsepower, decimal displacement)
        {
            Type = type;
            Horsepower = horsepower;
            Displacement = displacement;
        }
        public EngineType Type { get; set; }
        public int Horsepower { get; set; }
        public decimal Displacement { get; set; }
        public void Report()
        {
            Console.WriteLine($"Engine Details: Type: {Type}, Horsepower: {Horsepower} HP, Displacement: {Displacement} L");
        }
    }

    public enum EngineType
    {
        Petrol,
        Diesel,
        Electric,
        Hybrid
    }
}
