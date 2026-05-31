namespace Lab6_Version1
{
    public class HyperspectralCamera
    {
        private string _spectralMap = "Карта поглинання світла шкірою";
        public void IdentifyMaterials(Service service) => service.Log($"Гіперкамера: Ідентифікація матеріалів на основі ({_spectralMap}).");
    }
}