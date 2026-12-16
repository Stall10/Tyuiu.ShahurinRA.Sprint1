using Tyuiu.ShahurinRA.Sprint1.Task5.V7.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task5.V7.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void AngleToHoursMinutes_ReturnsWholeMinutes()
        {
            DataService ds = new DataService();
            Assert.AreEqual(6, ds.AngleToHoursMinutes(180));
            Assert.AreEqual(2, ds.AngleToHoursMinutes(75));
        }
    }
}

