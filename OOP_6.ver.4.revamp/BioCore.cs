namespace Lab6_Version1
{
    public class BioCore
    {
        private string _bodyParameters = "Нормальний індекс маси";
        private string _risks = "Низький ризик захворювань";
        private string _norms = "Відповідає віковій нормі";

        public void AnalyzeBioIndicators(Service service) => service.Log($"Біоядро: Аналіз індикаторів. ({_bodyParameters})");
        public void GenerateReports(Service service) => service.Log($"Біоядро: Звіт сформовано. Ризики: {_risks}. Норми: {_norms}.");
    }
}