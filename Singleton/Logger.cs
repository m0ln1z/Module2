using System.Text;

namespace Singleton
{
    /// <summary>
    /// Потокобезопасный класс Logger, реализующий паттерн "Одиночка"
    /// </summary>
    public sealed class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();
        private readonly object _fileLock = new object();
        private LogLevel _currentLogLevel;
        private readonly string _logFilePath;

        /// <summary>
        /// Приватный конструктор для предотвращения создания объектов извне
        /// </summary>
        private Logger()
        {
            _currentLogLevel = LogLevel.INFO;
            _logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "application.log");
            
            // Создаем файл лога, если он не существует
            if (!File.Exists(_logFilePath))
            {
                File.Create(_logFilePath).Close();
            }
        }

        /// <summary>
        /// Статический метод для получения единственного экземпляра класса (потокобезопасный)
        /// </summary>
        /// <returns>Единственный экземпляр Logger</returns>
        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                }
            }
            return _instance;
        }

        /// <summary>
        /// Метод для записи сообщений в файл
        /// </summary>
        /// <param name="message">Сообщение для записи</param>
        /// <param name="level">Уровень логирования</param>
        public void Log(string message, LogLevel level)
        {
            // Проверяем, нужно ли записывать сообщение с данным уровнем
            if (level < _currentLogLevel)
            {
                return;
            }

            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] [Thread: {Thread.CurrentThread.ManagedThreadId}] {message}";

            // Потокобезопасная запись в файл
            lock (_fileLock)
            {
                try
                {
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine, Encoding.UTF8);
                    
                    // Также выводим в консоль для наглядности
                    ConsoleColor originalColor = Console.ForegroundColor;
                    Console.ForegroundColor = GetConsoleColor(level);
                    Console.WriteLine(logEntry);
                    Console.ForegroundColor = originalColor;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при записи в лог-файл: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Метод для установки минимального уровня логирования
        /// </summary>
        /// <param name="level">Минимальный уровень логирования</param>
        public void SetLogLevel(LogLevel level)
        {
            lock (_lock)
            {
                _currentLogLevel = level;
                Log($"Уровень логирования изменен на {level}", LogLevel.INFO);
            }
        }

        /// <summary>
        /// Получает текущий уровень логирования
        /// </summary>
        /// <returns>Текущий уровень логирования</returns>
        public LogLevel GetLogLevel()
        {
            return _currentLogLevel;
        }

        /// <summary>
        /// Получает путь к файлу логов
        /// </summary>
        /// <returns>Путь к файлу логов</returns>
        public string GetLogFilePath()
        {
            return _logFilePath;
        }

        /// <summary>
        /// Метод для очистки файла логов
        /// </summary>
        public void ClearLog()
        {
            lock (_fileLock)
            {
                try
                {
                    File.WriteAllText(_logFilePath, string.Empty);
                    Log("Лог-файл очищен", LogLevel.INFO);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при очистке лог-файла: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Удобные методы для различных уровней логирования
        /// </summary>
        public void LogInfo(string message) => Log(message, LogLevel.INFO);
        public void LogWarning(string message) => Log(message, LogLevel.WARNING);
        public void LogError(string message) => Log(message, LogLevel.ERROR);

        /// <summary>
        /// Получает цвет консоли для различных уровней логирования
        /// </summary>
        /// <param name="level">Уровень логирования</param>
        /// <returns>Цвет консоли</returns>
        private static ConsoleColor GetConsoleColor(LogLevel level)
        {
            return level switch
            {
                LogLevel.INFO => ConsoleColor.White,
                LogLevel.WARNING => ConsoleColor.Yellow,
                LogLevel.ERROR => ConsoleColor.Red,
                _ => ConsoleColor.White
            };
        }
    }
}