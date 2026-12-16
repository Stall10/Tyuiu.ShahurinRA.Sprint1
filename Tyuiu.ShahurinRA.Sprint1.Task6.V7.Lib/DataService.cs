using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.ShahurinRA.Sprint1.Task6.V7.Lib
{
    public class DataService : ISprint1Task6V7
    {
        public string DeleteLastLetter(string value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.Length > 0 ? word[..^1] : string.Empty));
        }
    }
}
