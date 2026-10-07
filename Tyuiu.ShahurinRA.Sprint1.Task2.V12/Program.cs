using Tyuiu.ShahurinRA.Sprint1.Task2.V12.Lib;

namespace Tyuiu.ShahurinRA.Sprint1.Task1.V26
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                             *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                         *");
            Console.WriteLine("* Задание #1                                                          *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                            *");
            Console.WriteLine("* Известны длины стороны параллелепипеда. Вычислить объем параллелепипеда.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();

            int x, y, z;
            DataService ds = new DataService();
            Console.WriteLine("Введите значение длинны (в см):");
            x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите значение высоты  (в см):");
            y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите значение ширины (в см):");
            z = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Объём =" + ds.CalculateParallelepipedVolume(x, y, z) + "см");
            Console.ReadLine();

        }
    }
}