namespace Lab6_Version1
{
    public class AudioModule
    {
        private string _micType = "Спрямований масив";
        private string _sensitivity = "-32 dB";

        public void ReceiveCommands(Service service) => service.Log($"Аудіомодуль ({_micType}): Прийом голосової команди.");
        public void VoiceResponses(Service service) => service.Log("Аудіомодуль: Озвучення рекомендацій.");
    }
}