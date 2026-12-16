using Tyuiu.ShahurinRA.Sprint1.Task6.V7.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task6.V7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #1 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ: Напечатать все слова введённого текста, удалив из каждого      *");
            Console.WriteLine("* последнюю букву.                                                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();
            Console.Write("Введите текст: ");
            string text = Console.ReadLine() ?? string.Empty;
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.DeleteLastLetter(text));
        }
    }
}
