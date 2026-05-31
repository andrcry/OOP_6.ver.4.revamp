namespace Lab6_Version1
{
    public class TouchDisplay
    {
        private string _sensorType = "OLED Multi-touch";
        private string _resolution = "8K";

        public void Input(Service service) => service.Log($"Дисплей ({_sensorType}): Реєстрація торкання користувача.");
        public void Output(Service service) => service.Log($"Дисплей: Виведення графіків у роздільній здатності {_resolution}.");
        public void Control(Service service) => service.Log("Дисплей: Активація панелі управління.");
    }
}