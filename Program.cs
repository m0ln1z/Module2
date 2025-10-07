using FactoryMethod;
using Singleton;

namespace DesignPatterns
{
    /// <summary>
    /// Главный класс программы, демонстрирующий работу паттернов "Фабричный метод" и "Одиночка"
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация паттернов проектирования ===");
            Console.WriteLine("1. Паттерн 'Фабричный метод' - Система транспортных средств");
            Console.WriteLine("2. Паттерн 'Одиночка' - Система логирования");
            Console.WriteLine();

            // Получаем экземпляр логгера
            Logger logger = Logger.GetInstance();
            logger.LogInfo("Запуск приложения");

            bool continueProgram = true;
            while (continueProgram)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1 - Демонстрация фабричного метода");
                Console.WriteLine("2 - Демонстрация логгера (многопоточность)");
                Console.WriteLine("3 - Настройки логгера");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string? choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        DemonstrateFactoryMethod();
                        break;
                    case "2":
                        DemonstrateLogger();
                        break;
                    case "3":
                        ConfigureLogger();
                        break;
                    case "0":
                        continueProgram = false;
                        logger.LogInfo("Завершение работы приложения");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        logger.LogWarning($"Неверный ввод пользователя: {choice}");
                        break;
                }
            }
        }

        /// <summary>
        /// Демонстрация паттерна "Фабричный метод"
        /// </summary>
        static void DemonstrateFactoryMethod()
        {
            Logger logger = Logger.GetInstance();
            logger.LogInfo("Начало демонстрации фабричного метода");

            Console.WriteLine("\n=== Демонстрация паттерна 'Фабричный метод' ===");
            
            // Словарь фабрик для упрощения выбора
            Dictionary<string, TransportFactory> factories = new Dictionary<string, TransportFactory>
            {
                { "1", new CarFactory() },
                { "2", new MotorcycleFactory() },
                { "3", new PlaneFactory() },
                { "4", new BicycleFactory() }
            };

            Console.WriteLine("Выберите тип транспортного средства:");
            Console.WriteLine("1 - Автомобиль");
            Console.WriteLine("2 - Мотоцикл");
            Console.WriteLine("3 - Самолет");
            Console.WriteLine("4 - Велосипед");
            Console.Write("Ваш выбор: ");

            string? transportChoice = Console.ReadLine();

            if (factories.ContainsKey(transportChoice ?? ""))
            {
                TransportFactory factory = factories[transportChoice!];

                Console.Write("Введите модель транспортного средства (или нажмите Enter для модели по умолчанию): ");
                string? model = Console.ReadLine();

                Console.Write("Введите скорость транспортного средства (или нажмите Enter для скорости по умолчанию): ");
                string? speedInput = Console.ReadLine();

                ITransport transport;

                if (string.IsNullOrWhiteSpace(model) && string.IsNullOrWhiteSpace(speedInput))
                {
                    transport = factory.CreateTransport();
                }
                else
                {
                    model = string.IsNullOrWhiteSpace(model) ? "Custom Model" : model;
                    int speed = int.TryParse(speedInput, out int parsedSpeed) ? parsedSpeed : 100;
                    transport = factory.CreateTransport(model, speed);
                }

                Console.WriteLine($"\nСоздано транспортное средство: {transport.GetType().Name}");
                Console.WriteLine($"Модель: {transport.Model}");
                Console.WriteLine($"Скорость: {transport.Speed} км/ч");

                logger.LogInfo($"Создано транспортное средство: {transport.GetType().Name}, модель: {transport.Model}, скорость: {transport.Speed}");

                Console.WriteLine("\nДемонстрация поведения:");
                transport.Move();
                transport.FuelUp();
            }
            else
            {
                Console.WriteLine("Неверный выбор транспортного средства.");
                logger.LogWarning($"Неверный выбор транспортного средства: {transportChoice}");
            }

            logger.LogInfo("Окончание демонстрации фабричного метода");
        }

        /// <summary>
        /// Демонстрация многопоточной работы логгера
        /// </summary>
        static void DemonstrateLogger()
        {
            Logger logger = Logger.GetInstance();
            logger.LogInfo("Начало демонстрации многопоточного логирования");

            Console.WriteLine("\n=== Демонстрация многопоточного логирования ===");
            Console.WriteLine("Запускается несколько потоков, которые будут писать логи...");

            List<Task> tasks = new List<Task>();

            // Создаем несколько задач для демонстрации многопоточности
            for (int i = 1; i <= 5; i++)
            {
                int taskId = i;
                Task task = Task.Run(() =>
                {
                    Random random = new Random();
                    
                    for (int j = 1; j <= 3; j++)
                    {
                        // Случайная задержка для имитации работы
                        Thread.Sleep(random.Next(100, 500));
                        
                        // Записываем логи разных уровней
                        switch (random.Next(1, 4))
                        {
                            case 1:
                                logger.LogInfo($"Задача {taskId}: Информационное сообщение #{j}");
                                break;
                            case 2:
                                logger.LogWarning($"Задача {taskId}: Предупреждение #{j}");
                                break;
                            case 3:
                                logger.LogError($"Задача {taskId}: Ошибка #{j}");
                                break;
                        }
                    }
                });
                
                tasks.Add(task);
            }

            // Ждем завершения всех задач
            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("Многопоточное логирование завершено.");
            Console.WriteLine($"Логи записаны в файл: {logger.GetLogFilePath()}");
            
            logger.LogInfo("Окончание демонстрации многопоточного логирования");
        }

        /// <summary>
        /// Настройка параметров логгера
        /// </summary>
        static void ConfigureLogger()
        {
            Logger logger = Logger.GetInstance();
            
            Console.WriteLine("\n=== Настройки логгера ===");
            Console.WriteLine($"Текущий уровень логирования: {logger.GetLogLevel()}");
            Console.WriteLine($"Путь к файлу логов: {logger.GetLogFilePath()}");
            
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 - Изменить уровень логирования");
            Console.WriteLine("2 - Очистить лог-файл");
            Console.WriteLine("3 - Тестировать все уровни логирования");
            Console.WriteLine("0 - Назад");
            Console.Write("Ваш выбор: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ChangeLogLevel();
                    break;
                case "2":
                    logger.ClearLog();
                    Console.WriteLine("Лог-файл очищен.");
                    break;
                case "3":
                    TestAllLogLevels();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }

        /// <summary>
        /// Изменение уровня логирования
        /// </summary>
        static void ChangeLogLevel()
        {
            Logger logger = Logger.GetInstance();

            Console.WriteLine("Выберите уровень логирования:");
            Console.WriteLine("1 - INFO (записывать все сообщения)");
            Console.WriteLine("2 - WARNING (записывать предупреждения и ошибки)");
            Console.WriteLine("3 - ERROR (записывать только ошибки)");
            Console.Write("Ваш выбор: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    logger.SetLogLevel(LogLevel.INFO);
                    break;
                case "2":
                    logger.SetLogLevel(LogLevel.WARNING);
                    break;
                case "3":
                    logger.SetLogLevel(LogLevel.ERROR);
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }

            Console.WriteLine($"Уровень логирования изменен на: {logger.GetLogLevel()}");
        }

        /// <summary>
        /// Тестирование всех уровней логирования
        /// </summary>
        static void TestAllLogLevels()
        {
            Logger logger = Logger.GetInstance();

            Console.WriteLine("Тестирование всех уровней логирования...");
            
            logger.LogInfo("Это информационное сообщение");
            logger.LogWarning("Это предупреждающее сообщение");
            logger.LogError("Это сообщение об ошибке");
            
            Console.WriteLine("Тестирование завершено. Проверьте консоль и лог-файл.");
        }
    }
}