using System.Globalization;
using Tyuiu.ShahurinRA.Sprint1.Task5.V7.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task5.V7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ: Определить полное количество часов от начала суток, когда     *");
            Console.WriteLine("* часовая стрелка повернулась на заданный угол (первая половина дня).     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();
            Console.Write("Введите угол f (0 < f < 360 градусов): ");
            double f = double.Parse(Console.ReadLine()!, CultureInfo.CurrentCulture);
            DataService ds = new DataService();
            int hours = ds.AngleToHoursMinutes(f);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"h = {hours}");
        }
    }
}
