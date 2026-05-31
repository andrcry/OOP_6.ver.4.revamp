namespace Lab6_Version1
{
    public class BiaAnalyzer
    {
        private string _tissuePercentage = "Жир: 15%, М'язи: 45%";
        public void Measure(Service service) => service.Log("BIA-Аналізатор: Вимірювання біоелектричного імпедансу...");
        public void Transmit(Service service) => service.Log($"BIA-Аналізатор: Передача даних ({_tissuePercentage}) до біоядра.");
    }
}