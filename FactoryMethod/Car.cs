namespace FactoryMethod
{
    /// <summary>
    /// Класс автомобиля, реализующий интерфейс ITransport
    /// </summary>
    public class Car : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Car(string model = "Generic Car", int speed = 120)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Автомобиль {Model} едет по дороге со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправляем автомобиль {Model} бензином на АЗС");
        }
    }
}