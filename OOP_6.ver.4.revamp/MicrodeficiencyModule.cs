namespace Lab6_Version1
{
    public class MicrodeficiencyModule
    {
        private string _elementsNames = "Цинк, Магній, Вітамін D";
        private string _deficiencyLevel = "Легкий дефіцит Магнію";

        public void CompareWithNorm(Service service) => service.Log($"Модуль мікродефіцитів: Порівняння елементів ({_elementsNames}) з нормою.");
        public void Recommend(Service service) => service.Log($"Модуль мікродефіцитів: Рекомендація - поповнити рівень Магнію. Стан: {_deficiencyLevel}.");
    }
}