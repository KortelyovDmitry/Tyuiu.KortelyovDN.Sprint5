using Tyuiu.KortelyovDN.Sprint5.Task4.V30.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task4.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask4V0.txt";
            Console.WriteLine("Данные находятся в файле: " + path);

            if (File.Exists(path))
            {
                Console.WriteLine("Значение в файле (X): " + File.ReadAllText(path).Trim());
            }
            else
            {
                Console.WriteLine("Внимание: файл не найден по пути " + path);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine("Результат = " + res);

            Console.ReadKey();
        }
    }
}