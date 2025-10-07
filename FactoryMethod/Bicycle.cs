namespace FactoryMethod
{
    /// <summary>
    /// Класс велосипеда, реализующий интерфейс ITransport (дополнительное задание)
    /// </summary>
    public class Bicycle : ITransport
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Bicycle(string model = "Generic Bicycle", int speed = 25)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Велосипед {Model} едет по велодорожке со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Велосипед {Model} не нуждается в топливе - это экологически чистый транспорт!");
        }
    }
}