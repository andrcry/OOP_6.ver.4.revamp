using Lab6_Version1;

namespace Lab6_Version1
{
    public class IntelligentScanner
    {
        // ==========================================
        // 1. ОГОЛОШЕННЯ ДЕЛЕГАТА ТА ПОДІЙ
        // ==========================================
        public delegate void ScannerEventHandler(Service service);

        public event ScannerEventHandler OnUserApproached;
        public event ScannerEventHandler OnFullScanStarted;
        public event ScannerEventHandler OnEmotionDetected;
        public event ScannerEventHandler OnNeuroActivated;
        public event ScannerEventHandler OnAppearanceModeled;

        // ==========================================
        // ПОЛЯ ТА АТРИБУТИ
        // ==========================================
        private int _id = 1;
        private string _model = "HealthPro 2040";
        private string _workMode = "Очікування";
        private string _userProfile = "Невідомий";

        // КОМПОЗИЦІЯ
        private TissueAnalyzer _tissueAnalyzer;
        private BioCore _bioCore;
        private MicrodeficiencyModule _microdeficiencyModule;
        private PersonalAppearanceModule _appearanceModule;
        private AICore _aiCore;
        private TouchDisplay _touchDisplay;
        private FaceRecognitionModule _faceRecognition;

        // АГРЕГАЦІЯ
        private HyperspectralCamera _hyperCam;
        private LidarScanner _lidar;
        private StereoCamera _stereoCam;
        private BiaAnalyzer _biaAnalyzer;
        private AudioModule _audioModule;
        private PowerDock _powerDock;

        public IntelligentScanner(
            HyperspectralCamera hyperCam, LidarScanner lidar,
            StereoCamera stereoCam, BiaAnalyzer biaAnalyzer, AudioModule audioModule, PowerDock powerDock)
        {
            
            _hyperCam = hyperCam;
            _lidar = lidar;
            _stereoCam = stereoCam;
            _biaAnalyzer = biaAnalyzer;
            _audioModule = audioModule;
            _powerDock = powerDock;

            _tissueAnalyzer = new TissueAnalyzer();
            _bioCore = new BioCore();
            _microdeficiencyModule = new MicrodeficiencyModule();
            _appearanceModule = new PersonalAppearanceModule();
            _aiCore = new AICore();
            _touchDisplay = new TouchDisplay();
            _faceRecognition = new FaceRecognitionModule();
        }

        public void Initialize(Service service)
        {
            _workMode = "Активний";
            service.Log($"\n=== Інтелектуальний сканер '{_model}' (ID: {_id}) ІНІЦІАЛІЗОВАНО ===");
            _powerDock.Power(service);
            _aiCore.Synchronize(service);
        }

        public void SelfDiagnostic(Service service) => service.Log("Сканер: Самодіагностика систем завершена.");
        public void SwitchMode(string mode, Service service) { _workMode = mode; service.Log($"Сканер: Режим '{_workMode}'."); }
        public void Personalize(Service service) => service.Log("Сканер: Збереження профілю.");

        // ==========================================
        // ОСНОВНИЙ СЦЕНАРІЙ (З ВИКЛИКОМ ПОДІЙ)
        // ==========================================
        public void RunScanningSession(EmotionSensor emotionSensor, NeuroInterface neuroInterface, Service service)
        {
            service.Log("\n--- 1. Активація та розпізнавання ---");
            // ПОДІЯ 1: Користувач підійшов
            OnUserApproached?.Invoke(service);
            _faceRecognition.Identify(service);
            _faceRecognition.ActivateSession(service);
            _userProfile = "Авторизований Користувач";

            service.Log("\n--- 2. Оцінка емоційного стану ---");
            emotionSensor.AnalyzeMood(service);
            emotionSensor.TransmitToAI(service);
            // ПОДІЯ 3: Виявлено емоції (згідно завдання)
            OnEmotionDetected?.Invoke(service);
            _aiCore.Analyze(service);

            service.Log("\n--- 3. Повний 3D-скан тіла ---");
            // ПОДІЯ 2: Початок повного сканування
            OnFullScanStarted?.Invoke(service);
            _lidar.Build3DMap(service);
            _stereoCam.Scan(service);
            _hyperCam.IdentifyMaterials(service);

            service.Log("\n--- 4. Аналіз складу тіла та тканин ---");
            _biaAnalyzer.Measure(service);
            _biaAnalyzer.Transmit(service);
            _tissueAnalyzer.Scan(service);
            _tissueAnalyzer.Analyze(service);
            _bioCore.AnalyzeBioIndicators(service);
            _microdeficiencyModule.CompareWithNorm(service);

            service.Log("\n--- 5. Моделювання та прогнозування ---");
            _aiCore.Predict(service);
            _appearanceModule.Model(service);
            // ПОДІЯ 5: Моделювання зовнішності
            OnAppearanceModeled?.Invoke(service);
            // _visualizer.Visualize(service);

            service.Log("\n--- 6. Взаємодія та завершення ---");
            _touchDisplay.Output(service);
            _microdeficiencyModule.Recommend(service);
            // ПОДІЯ 4: Активація нейроінтерфейсу
            OnNeuroActivated?.Invoke(service);
            neuroInterface.SendCommands(service);

            Personalize(service);
            SwitchMode("Очікування", service);
            _powerDock.Charge(service);
        }
    }
}