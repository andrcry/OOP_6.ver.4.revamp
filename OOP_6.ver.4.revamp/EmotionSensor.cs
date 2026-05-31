namespace Lab6_Version1
{
    public class EmotionSensor
    {
        private int _stressLevel;
        private string _mood;

        // Конструктор приймає дані користувача
        public EmotionSensor(int stressLevel, string mood)
        {
            _stressLevel = stressLevel;
            _mood = mood;
        }

        public void AnalyzeMood(Service service) => service.Log($"Сенсор емоцій: Аналіз... Настрій: {_mood}, Стрес: {_stressLevel}%.");
        public void TransmitToAI(Service service) => service.Log("Сенсор емоцій: Передача психометричних даних до ШІ.");
    }
}