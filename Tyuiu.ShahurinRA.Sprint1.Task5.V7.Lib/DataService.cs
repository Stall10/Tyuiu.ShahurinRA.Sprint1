using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.ShahurinRA.Sprint1.Task5.V7.Lib
{
    public class DataService : ISprint1Task5V7
    {
        public int AngleToHoursMinutes(double f)
        {
            if (double.IsNaN(f) || double.IsInfinity(f) || f <= 0 || f >= 360)
                throw new ArgumentOutOfRangeException(nameof(f), "Угол должен быть больше 0 и меньше 360 градусов.");
            return (int)(f / 30.0);
        }
    }
}
