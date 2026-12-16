using Tyuiu.ShahurinRA.Sprint1.Task7.V3.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task7.V3.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Calculate_UsesFormulaAndRoundsToThreePlaces()
        {
            DataService ds = new DataService();
            double expected = Math.Round((3 + Math.Exp(2 - 1)) / (1 + Math.Abs(2 - Math.Tan(1))), 3);
            Assert.AreEqual(expected, ds.Calculate(1, 2));
            Assert.AreEqual(4.0, ds.Calculate(0, 1));
        }
    }
}

