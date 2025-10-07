namespace FactoryMethod
{
    /// <summary>
    /// Интерфейс для всех типов транспортных средств
    /// </summary>
    public interface ITransport
    {
        /// <summary>
        /// Метод для отображения движения транспортного средства
        /// </summary>
        void Move();

        /// <summary>
        /// Метод для заправки топливом
        /// </summary>
        void FuelUp();

        /// <summary>
        /// Свойства транспортного средства
        /// </summary>
        string Model { get; set; }
        int Speed { get; set; }
    }
}