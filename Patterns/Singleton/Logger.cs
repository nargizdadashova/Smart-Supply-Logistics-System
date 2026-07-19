using System;
using System.IO;

namespace nyatproje.Patterns.Singleton
{
    public sealed class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();
        private readonly string _filePath;

        // private constructor: hiç kimse dışarıdan new Logger() yapamaz
        private Logger() 
        {
            
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");

            // Logger ilk açıldığında dosyaya bir başlangıç çizgisi atalım
            File.AppendAllText(_filePath, $"--- Logger Session Started: {DateTime.Now} ---{Environment.NewLine}");
        }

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

        public void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LOG: {message}";

            try
            {
                // Sadece dosyaya yazar
                File.AppendAllText(_filePath, logEntry + Environment.NewLine);
            }
            catch
            {
                
            }
        }
    }
}