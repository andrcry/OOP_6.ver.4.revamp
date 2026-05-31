using System;
using System.IO;
using System.Threading;

namespace Lab6_Version1
{
    public class Service
    {
        private string _logFilePath = "Protocol.txt";
        private int _lineDelayMs = 1200;

        // Метод для виведення результатів сканування
        public void Log(string message)
        {
            // 1. Запис у файл миттєвий
            using (StreamWriter writer = new StreamWriter(_logFilePath, true))
            {
                writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
            }

            // 2. Рядок виводиться ОДРАЗУ весь (без посимвольного уповільнення)
            Console.WriteLine(message);

            // 3. ЗАТРИМКА перед тим, як з'явиться наступний пункт
            Thread.Sleep(_lineDelayMs);
        }

        public string ReadString(string prompt)
        {
            Console.Write(prompt + ": "); // Питання з'являється миттєво
            return Console.ReadLine() ?? string.Empty;
        }

        public int ReadInt(string prompt)
        {
            Console.Write(prompt + ": "); // Питання з'являється миттєво
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                return result;
            }
            return 0;
        }
    }
}