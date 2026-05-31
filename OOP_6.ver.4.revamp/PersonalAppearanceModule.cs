namespace Lab6_Version1
{
    public class PersonalAppearanceModule
    {
        private string _faceShape = "Овал";
        private string _bodySize = "M";
        private string _style = "Спортивний";

        public void Model(Service service) => service.Log("Модуль зовнішності: Моделювання 3D-аватара...");
        public void Change(Service service) => service.Log($"Модуль зовнішності: Застосування стилю '{_style}' для форми обличчя '{_faceShape}'.");
        public void SaveImage(Service service) => service.Log("Модуль зовнішності: Образ збережено.");
    }
}