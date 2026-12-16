using System.Globalization;
using Tyuiu.ShahurinRA.Sprint1.Task7.V3.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task7.V3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ: Вычислить выражение по введённым значениям. Ответ округлить    *");
            Console.WriteLine("* до 3 знаков после запятой.                                              *");
            Console.WriteLine("* z = (3 + e^(y - 1)) / (1 + x^2 * |y - tg(x)|)                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();
            Console.Write("Введите значение x (в радианах): ");
            double x = double.Parse(Console.ReadLine()!, CultureInfo.CurrentCulture);
            Console.Write("Введите значение y: ");
            double y = double.Parse(Console.ReadLine()!, CultureInfo.CurrentCulture);
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(x, y).ToString("F3", CultureInfo.CurrentCulture));
        }
    }
}
