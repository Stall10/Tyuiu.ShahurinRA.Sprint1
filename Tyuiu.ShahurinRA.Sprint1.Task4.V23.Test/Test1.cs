using Tyuiu.ShahurinRA.Sprint1.Task4.V23.Lib;

namespace Tyuiu.ShahurinRA.Sprint1.Task4.V23.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            var res = ds.Calculate(1, 5);
            Assert.AreEqual(Math.Sqrt(Math.Abs(1 + 5)) / Math.Abs(3 - 1), res);
        }
    }
}
