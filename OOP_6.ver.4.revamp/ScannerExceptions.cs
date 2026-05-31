using System;

namespace Lab6_Version1
{
    // Базовий виняток для нашої предметної області
    public class ScannerException : Exception
    {
        public ScannerException(string message) : base(message) { }
    }

    // 8 конкретних виняткових ситуацій
    public class UnrecognizedUserException : ScannerException { public UnrecognizedUserException() : base("Збій: Нерозпізнаний користувач.") { } }
    public class LowImageQualityException : ScannerException { public LowImageQualityException() : base("Збій: Низька якість зображення через сторонні предмети.") { } }
    public class BiaSensorFailureException : ScannerException { public BiaSensorFailureException() : base("Збій: Пошкодження або відмова сенсора аналізатора складу тіла.") { } }
    public class ScanInterruptedException : ScannerException { public ScanInterruptedException() : base("Збій: Сканування перервано через рух користувача.") { } }
    public class BioCoreConnectionException : ScannerException { public BioCoreConnectionException() : base("Збій: Відсутність зв’язку з біоаналітичним ядром.") { } }
    public class CriticalPowerException : ScannerException { public CriticalPowerException() : base("Збій: Відсутність живлення / критичний заряд.") { } }
    public class VisualizerOverheatException : ScannerException { public VisualizerOverheatException() : base("Збій: Перевищено допустимий рівень температури в модулі візуалізації.") { } }
    public class NeuroInterfaceFailureException : ScannerException { public NeuroInterfaceFailureException() : base("Збій: Збій у роботі нейроінтерфейсу.") { } }
}