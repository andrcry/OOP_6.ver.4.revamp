namespace Lab6_Version1
{
    public class FaceRecognitionModule
    {
        private string _userId = "ID-77429";

        public void Identify(Service service) => service.Log($"Розпізнавання особи: Сканування сітківки... Ідентифіковано {_userId}.");
        public void ActivateSession(Service service) => service.Log("Розпізнавання особи: Сесію безпечно активовано.");
    }
}