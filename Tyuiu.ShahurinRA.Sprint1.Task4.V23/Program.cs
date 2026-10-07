using Tyuiu.ShahurinRA.Sprint1.Task4.V23.Lib;

namespace Tyuiu.ShahurinRA.Sprint1.Task4.V23
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                             *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                         *");
            Console.WriteLine("* Задание #4                                                          *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                            *");
            Console.WriteLine("* Написать программу, которая запрашивает у пользователя исходные данные, вычисляет результат по формуле и печатает его на экране. Ответ округлите до 3 знаков после запятой.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine()!);

            Console.Write("Введите значение y: ");
            double y = double.Parse(Console.ReadLine()!);
            
            DataService ds = new DataService();
            
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(x, y));
            Console.ReadLine();

        }
    }
}