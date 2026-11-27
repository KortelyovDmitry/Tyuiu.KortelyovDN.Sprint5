using System.IO;
using Tyuiu.KortelyovDN.Sprint5.Task0.V17.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task0.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");

            if (File.Exists(res))
            {
                Console.WriteLine("Значение в файле: " + File.ReadAllText(res));
            }

            Console.ReadKey();
        }
    }
}