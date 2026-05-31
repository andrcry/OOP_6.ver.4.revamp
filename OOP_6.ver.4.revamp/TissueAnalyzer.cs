namespace Lab6_Version1
{
    public class TissueAnalyzer
    {
        private string _tissueType = "М'язові та жирові тканини";
        private string _moleculesContent = "Вода 65%, Білок 20%";
        private string _markers = "Без аномалій";

        public void Scan(Service service) => service.Log("Аналізатор тканин: Сканування...");
        public void Analyze(Service service) => service.Log($"Аналізатор тканин: Аналіз ({_tissueType}, {_moleculesContent})");
        public void Detect(Service service) => service.Log($"Аналізатор тканин: Виявлення маркерів - {_markers}.");
    }
}