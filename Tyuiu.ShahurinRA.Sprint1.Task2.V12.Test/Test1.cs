using Tyuiu.ShahurinRA.Sprint1.Task2.V12.Lib;
using Tyuiu.ShahurinRA.Sprint1.Task2.V12;

namespace Tyuiu.ShahurinRA.Sprint1.Task2.V12.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            var res = ds.CalculateParallelepipedVolume(1,5,8);
            Assert.AreEqual(1*5*8, res);
        }
    }
}
