namespace Mechanoids.Cars
{
    public static class CarsLibrary
    {
        public static HashSet<string> AvailiableMakes { get; set; } =
            new HashSet<string> { "Toyota", "Ford", "Honda", "Chevrolet", "BMW", "Audi", "Mercedes-Benz", "Volkswagen", "Nissan", "Hyundai", "Volvo", "Tesla" };
    }
}
