using Tyuiu.ShahurinRA.Sprint1.Task6.V7.Lib;
namespace Tyuiu.ShahurinRA.Sprint1.Task6.V7.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void DeleteLastLetter_RemovesLastCharacterOfEachWord()
        {
            DataService ds = new DataService();
            Assert.AreEqual("Приве ми", ds.DeleteLastLetter("Привет мир"));
            Assert.AreEqual(" ab", ds.DeleteLastLetter("a  abc"));
        }
    }
}

