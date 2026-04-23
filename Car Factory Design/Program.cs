using Car_Factory_Design;

public enum EngineType { Gasoline, Electric, Hybrid }

public static class CarFactory
{
    public static Car CreateCar(EngineType type)
    {
        IEngine engine = type switch
        {
            EngineType.Gasoline => new GasolineEngine(),
            EngineType.Electric => new ElectronicEngine(),
            EngineType.Hybrid => new MixedHybridEngine(),
            _ => throw new ArgumentException("Invalid engine type")
        };
        return new Car(engine);
    }

    public static void ReplaceEngine(Car car, EngineType newType)
    {
        Console.WriteLine($"--- Replacing engine with {newType} ---");
        car.Engine = CreateCar(newType).Engine;
    }
}

class Program
{
    static void Main()
    {
        // 1. Create a Hybrid Car
        Console.WriteLine("=== Testing Hybrid Car ===");
        Car myCar = CarFactory.CreateCar(EngineType.Hybrid);
        myCar.Start();

        myCar.Accelerate(); // 20 - Electric
        myCar.Accelerate(); // 40 - Electric
        myCar.Accelerate(); // 60 - Gas

        myCar.Brake();      // 40 - Electric
        myCar.Brake();      // 20
        myCar.Brake();      // 0
        myCar.Stop();

        // 2. Test Engine Replacement
        Console.WriteLine("\n=== Testing Engine Replacement ===");
        Car raceCar = CarFactory.CreateCar(EngineType.Electric);
        raceCar.Start();
        raceCar.Accelerate();

        CarFactory.ReplaceEngine(raceCar, EngineType.Gasoline);
        raceCar.Accelerate(); // Now using Gas engine

        raceCar.Brake();
        raceCar.Brake();
        raceCar.Stop();
    }
}