using Tyuiu.KortelyovDN.Sprint5.Task7.V28.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task7.V28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask7V28.txt";
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.LoadDataAndSave(path);

            Console.WriteLine("Файл сохранен: " + res);
            Console.WriteLine("Создан!");

            if (File.Exists(res))
            {
                Console.WriteLine("Результат из файла:");
                Console.WriteLine(File.ReadAllText(res));
            }

            Console.ReadKey();
        }
    }
}