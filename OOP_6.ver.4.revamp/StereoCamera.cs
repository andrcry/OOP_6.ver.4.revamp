namespace Lab6_Version1
{
    public class StereoCamera
    {
        private string _2dPlusDepth = "RGB-D потік активний";
        public void Scan(Service service) => service.Log($"Стереокамера: Початок сканування ({_2dPlusDepth}).");
        public void Orient(Service service) => service.Log("Стереокамера: Орієнтація моделі в просторі.");
    }
}