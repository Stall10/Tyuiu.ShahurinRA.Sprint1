using Tyuiu.ShahurinRA.Sprint1.Task3.V19.Lib;

namespace Tyuiu.ShahurinRA.Sprint1.Task3.V19
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                             *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                         *");
            Console.WriteLine("* Задание #3                                                          *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                            *");
            Console.WriteLine("* Написать программу, которая запрашивает у пользователя исходные данные, выполняет указанные расчёты и печатает результат на экране.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();

            int x1, y1, x2, y2;
            DataService ds = new DataService();
            Console.WriteLine("Введите координату x1");
            x1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите Введите координату x2");
            x2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите Введите координату y1");
            y1 = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Введите Введите координату y2");
            y2 = Convert.ToInt32(Console.ReadLine());

            if (x1 >= 1 && x1 <= 8 && y1 >= 1 && y1 <= 8 && x2 >= 1 && x2 <= 8){ }
            else
            {
                Console.WriteLine("Ошибка: координаты должны быть от 1 до 8.");
            }
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.ElephCanMove(x1,x2,y1,y2));
            Console.ReadLine();

        }
    }
}