namespace Lab6_Version1
{
    public class PowerDock
    {
        private int _power = 2000;
        private string _portTypes = "Бездротова магнітна індукція";

        public void Charge(Service service) => service.Log($"Док-станція: Початок зарядки ({_power} Вт).");
        public void Power(Service service) => service.Log($"Док-станція: Живлення системи через ({_portTypes}).");
        public void Stabilize(Service service) => service.Log("Док-станція: Стабілізація напруги.");
    }
}