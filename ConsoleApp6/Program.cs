using Mechanoids.Cars;

var bentley = new Car("Honda", "Continental GT", 2022, "Black", 214995m);
bentley.Engine = new Engine(EngineType.Petrol, 626, 6.0m);
var tesla = new Car("Ford", "Model S", 2024, "White", 70234m);


bentley.Report();
tesla.Report();
CarsLibrary.AvailiableMakes.Add("Tesla");
tesla.Make = "Tesla";
bentley.Make = "Bentley";
