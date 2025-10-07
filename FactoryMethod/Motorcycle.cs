namespace FactoryMethod
{
    /// <summary>
    /// Класс мотоцикла, реализующий интерфейс ITransport
    /// </summary>
    public class Motorcycle : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Motorcycle(string model = "Generic Motorcycle", int speed = 180)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Мотоцикл {Model} мчится по дороге со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправляем мотоцикл {Model} высокооктановым бензином");
        }
    }
}