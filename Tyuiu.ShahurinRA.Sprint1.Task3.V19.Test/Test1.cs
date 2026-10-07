using Tyuiu.ShahurinRA.Sprint1.Task3.V19.Lib;

namespace Tyuiu.ShahurinRA.Sprint1.Task3.V19.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            bool res = ds.ElephCanMove(1,1,3,3);
            Assert.IsTrue(res);
        }
    }
}
