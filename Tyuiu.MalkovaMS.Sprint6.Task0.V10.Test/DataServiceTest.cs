using Tyuiu.MalkovaMS.Sprint6.Task0.V10.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task0.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            Assert.AreEqual(37.56, ds.Calculate(2));
        }
    }
}
