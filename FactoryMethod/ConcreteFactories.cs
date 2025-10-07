namespace FactoryMethod
{
    /// <summary>
    /// Конкретная фабрика для создания автомобилей
    /// </summary>
    public class CarFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed)
        {
            return new Car(model, speed);
        }

        public override ITransport CreateTransport()
        {
            return new Car();
        }
    }

    /// <summary>
    /// Конкретная фабрика для создания мотоциклов
    /// </summary>
    public class MotorcycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed)
        {
            return new Motorcycle(model, speed);
        }

        public override ITransport CreateTransport()
        {
            return new Motorcycle();
        }
    }

    /// <summary>
    /// Конкретная фабрика для создания самолетов
    /// </summary>
    public class PlaneFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed)
        {
            return new Plane(model, speed);
        }

        public override ITransport CreateTransport()
        {
            return new Plane();
        }
    }

    /// <summary>
    /// Конкретная фабрика для создания велосипедов
    /// </summary>
    public class BicycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed)
        {
            return new Bicycle(model, speed);
        }

        public override ITransport CreateTransport()
        {
            return new Bicycle();
        }
    }
}