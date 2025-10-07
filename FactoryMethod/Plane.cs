namespace FactoryMethod
{
    /// <summary>
    /// Класс самолета, реализующий интерфейс ITransport
    /// </summary>
    public class Plane : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Plane(string model = "Generic Plane", int speed = 900)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Самолет {Model} летит в небе со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправляем самолет {Model} авиационным керосином");
        }
    }
}