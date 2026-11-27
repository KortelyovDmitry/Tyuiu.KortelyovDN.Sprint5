using Tyuiu.KortelyovDN.Sprint5.Task3.V4.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task3.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 3;

            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");

            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))
            {
                double result = reader.ReadDouble();
                Console.WriteLine("Значение из файла: " + result);
            } 

            Console.ReadKey();
        }
    }
}