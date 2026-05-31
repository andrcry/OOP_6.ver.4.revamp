namespace Lab6_Version1
{
    public class NeuroInterface
    {
        private string _concentrationLevel;

        public NeuroInterface(string concentrationLevel)
        {
            _concentrationLevel = concentrationLevel;
        }

        public void ActivateFunctions(Service service) => service.Log("Нейроінтерфейс: Активація функцій на основі сигналів мозку.");
        public void SendCommands(Service service) => service.Log($"Нейроінтерфейс: Відправка ментальної команди (Концентрація: {_concentrationLevel}).");
    }
}