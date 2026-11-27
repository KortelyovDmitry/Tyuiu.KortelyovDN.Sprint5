using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KortelyovDN.Sprint5.Task4.V30.Lib
{
    public class DataService : ISprint5Task4V30
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();

            strX = strX.Replace(".", ",");

            double x = Convert.ToDouble(strX);

            double y = (Math.Pow(x, 3) - Math.Tan(x)) + 2.03 * x;
            return Math.Round(y, 3);
        }
    }
}