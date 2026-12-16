using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.ShahurinRA.Sprint1.Task7.V3.Lib
{
    public class DataService : ISprint1Task7V3
    {
        public double Calculate(double x, double y)
        {
            double denominator = 1 + x * x * Math.Abs(y - Math.Tan(x));
            return Math.Round((3 + Math.Exp(y - 1)) / denominator, 3);
        }
    }
}
