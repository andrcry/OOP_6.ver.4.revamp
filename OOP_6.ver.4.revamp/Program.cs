using Lab6_Version1;
using System;
using System.IO;

namespace Lab6_Version1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();
            File.WriteAllText("Protocol.txt", string.Empty);

            service.Log("=== СТАРТ СИМУЛЯЦІЇ ІНТЕЛЕКТУАЛЬНОГО СКАНЕРА 2040 ===\n");

            // 1. Створення агрегованих об'єктів
            HyperspectralCamera hyperCam = new HyperspectralCamera();
            LidarScanner lidar = new LidarScanner();
            StereoCamera stereoCam = new StereoCamera();
            BiaAnalyzer biaAnalyzer = new BiaAnalyzer();
            AudioModule audioModule = new AudioModule();
            PowerDock powerDock = new PowerDock();

            // 2. Створення композитного сканера
            IntelligentScanner scanner = new IntelligentScanner(
             hyperCam, lidar, stereoCam, biaAnalyzer, audioModule, powerDock);

            scanner.OnUserApproached += (srv) =>
            {
                srv.Log("\n[ПОДІЯ] Користувач підходить до сканера");
                srv.Log(" -> ДІЯ: Активація системи розпізнавання обличчя та ініціалізація сесії.");
            };

            scanner.OnFullScanStarted += (srv) =>
            {
                srv.Log("\n[ПОДІЯ] Початок повного сканування");
                srv.Log(" -> ДІЯ: Запуск ToF-лідара, стереокамери та BIA-сенсора.");
            };

            scanner.OnEmotionDetected += (srv) =>
            {
                srv.Log("\n[ПОДІЯ] Виявлено емоції");
                srv.Log(" -> ДІЯ: Обчислювальне ядро адаптує кольорову палітру інтерфейсу під настрій.");
            };

            scanner.OnNeuroActivated += (srv) =>
            {
                srv.Log("\n[ПОДІЯ] Активація нейроінтерфейсу");
                srv.Log(" -> ДІЯ: Встановлення нейрозв'язку для ментального підтвердження вибору зачіски.");
            };

            scanner.OnAppearanceModeled += (srv) =>
            {
                srv.Log("\n[ПОДІЯ] Моделювання зовнішності");
                srv.Log(" -> ДІЯ: Генерація стилю та трансляція через голографічний візуалізатор.");
            };

            service.Log("\n=== ДЕМОНСТРАЦІЯ ОБРОБКИ ВИКЛЮЧНИХ СИТУАЦІЙ ===");

            // Створюємо масив усіх 8 винятків для симуляції
            ScannerException[] testExceptions = {
             new UnrecognizedUserException(),
             new LowImageQualityException(),
             new BiaSensorFailureException(),
             new ScanInterruptedException(),
             new BioCoreConnectionException(),
             new CriticalPowerException(),
             new VisualizerOverheatException(),
             new NeuroInterfaceFailureException()
            };

            foreach (var ex in testExceptions)
            {
                try
                {
                    throw ex; // Штучно генеруємо помилку
                }
                catch (UnrecognizedUserException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Активовано процедуру повторної ідентифікації. Доступ заблоковано.");
                }
                catch (LowImageQualityException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Будь ласка, приберіть одяг чи сторонні предмети з тіла.");
                }
                catch (BiaSensorFailureException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Перехід у спрощений режим. Потрібне техобслуговування.");
                }
                catch (ScanInterruptedException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Активація стабілізації зображення. Повторне сканування...");
                }
                catch (BioCoreConnectionException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Ізоляція функцій біоаналізу. Збереження часткових результатів.");
                }
                catch (CriticalPowerException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Режим енергозбереження! Негайне збереження даних і завершення.");
                }
                catch (VisualizerOverheatException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Голограма відключена. Увімкнено резервний 2D-інтерфейс.");
                }
                catch (NeuroInterfaceFailureException e)
                {
                    service.Log($"[ОБРОБКА] {e.Message} Деактивація нейроконтролю. Перехід на ручне керування дисплеєм.");
                }
            }

            service.ReadString("[ДІЯ] Спробувати ручний перезапуск");
            service.ReadString("Перезапуск успішний...\n Запустити знову?");
            Console.Clear();
            scanner.Initialize(service);
            scanner.SelfDiagnostic(service);

            service.Log("\n--- ПІДГОТОВКА ДАНИХ (АСОЦІАЦІЯ) ---");
            // Інтерактивне введення (як у 4-й лабі)
            string mood = service.ReadString("Опишіть ваш поточний настрій (наприклад: Бадьорий, Втомлений)");
            int stress = service.ReadInt("Оцініть рівень вашого стресу від 0 до 100");
            string concentration = service.ReadString("Введіть ваш рівень концентрації (Низький/Високий)");

            // 3. Створення об'єктів асоціації на основі введених користувачем даних
            EmotionSensor emotionSensor = new EmotionSensor(stress, mood);
            NeuroInterface neuroInterface = new NeuroInterface(concentration);

            service.ReadString("\n[ДІЯ] Дані прийнято. Натисніть Enter для старту ПОВНОГО сеансу сканування...");
            Console.Clear();

            // Запуск головного процесу, передаємо наші налаштовані сенсори
            scanner.RunScanningSession(emotionSensor, neuroInterface, service);

            service.Log("\n=== СИМУЛЯЦІЮ ЗАВЕРШЕНО ===");

            service.ReadString("\n[ДІЯ] Натисніть Enter, щоб переглянути згенерований лог-файл (Protocol.txt)...");
            Console.Clear();
            Console.WriteLine("--- ВМІСТ PROTOCOL.TXT ---");
            if (File.Exists("Protocol.txt"))
            {
                Console.WriteLine(File.ReadAllText("Protocol.txt"));
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}