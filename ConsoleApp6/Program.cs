using Mechanoids.Cars;

var bentley = new Car("Honda", "Continental GT", 2022, "Black", 214995m);
bentley.Engine = new Engine(EngineType.Petrol, 626, 6.0m);
var tesla = new Car("Tesla", "Model S", 2024, "White", 70234m);

var Volvo = new Truck("Volvo", "FH16", 2023, "Blue", 120000m);
Volvo.VanCapacity = 44000;

var cars = new List<Car> { bentley, tesla, Volvo };
var random = new Random(); 
cars[random.Next(cars.Count)].Report();

//foreach (var car in cars)
//{
//    car.Report();
//    Console.WriteLine();
//}
