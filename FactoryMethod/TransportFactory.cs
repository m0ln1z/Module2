namespace FactoryMethod
{
    /// <summary>
    /// Абстрактный класс фабрики для создания транспортных средств
    /// </summary>
    public abstract class TransportFactory
    {
        /// <summary>
        /// Абстрактный метод для создания транспортного средства
        /// </summary>
        /// <param name="model">Модель транспортного средства</param>
        /// <param name="speed">Скорость транспортного средства</param>
        /// <returns>Объект типа ITransport</returns>
        public abstract ITransport CreateTransport(string model, int speed);

        /// <summary>
        /// Метод для создания транспортного средства с параметрами по умолчанию
        /// </summary>
        /// <returns>Объект типа ITransport</returns>
        public abstract ITransport CreateTransport();
    }
}