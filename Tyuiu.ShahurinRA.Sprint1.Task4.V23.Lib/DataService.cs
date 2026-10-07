using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.ShahurinRA.Sprint1.Task4.V23.Lib
{
    public class DataService : ISprint1Task4V23
    {
        public double Calculate(double x, double y)
        {
            if (Math.Abs(3 - x) == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль (при x = 3).");
                return(0);
            }

            return Math.Round(Math.Sqrt(Math.Abs(x + y)) / Math.Abs(3 - x), 3);
        }
    }
}
