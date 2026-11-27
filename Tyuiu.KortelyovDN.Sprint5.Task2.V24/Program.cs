using Tyuiu.KortelyovDN.Sprint5.Task2.V24.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task2.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[,] matrix = new int[3, 3]
            {
                { 6, 0, 6 },
                { -1, -8, 7 },
                { 5, 1, 0 }
            };

            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            Console.WriteLine("Массив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(matrix);

            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");

            Console.WriteLine("Значения в файле:");
            string fileText = File.ReadAllText(res);
            Console.WriteLine(fileText);

            Console.ReadKey();
        }
    }
}