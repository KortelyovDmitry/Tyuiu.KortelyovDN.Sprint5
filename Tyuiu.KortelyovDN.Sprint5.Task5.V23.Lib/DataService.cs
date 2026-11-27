using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KortelyovDN.Sprint5.Task5.V23.Lib
{
    public class DataService : ISprint5Task5V23
    {
        public double LoadFromDataFile(string path)
        {
            double min = double.MaxValue;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string val in values)
                    {
                        string cleanVal = val.Trim().Replace(".", ",");

                        if (double.TryParse(cleanVal, out double number))
                        {
                            if (number % 1 != 0)
                            {
                                if (number < min)
                                {
                                    min = number;
                                }
                            }
                        }
                    }
                }
            }

            return Math.Round(min, 3);
        }
    }
}