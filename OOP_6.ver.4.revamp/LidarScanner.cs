namespace Lab6_Version1
{
    public class LidarScanner
    {
        private double _depth = 3.5;
        private string _contour = "Висока деталізація";
        private string _scale = "1:1";

        public void Build3DMap(Service service) => service.Log($"Лідар: Побудова 3D-карти (Глибина: {_depth}м, Масштаб: {_scale}).");
        public void MeasureAccurately(Service service) => service.Log($"Лідар: Точні виміри контурів ({_contour}).");
    }
}