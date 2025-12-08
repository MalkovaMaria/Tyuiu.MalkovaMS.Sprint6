using Tyuiu.MalkovaMS.Sprint6.Task5.V13.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task5.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = @"C:\DataSprint6\InPutDataFileTask5V13.txt";
            double[] wait = { -13, -19, -9.82, -9.71, 3.36, 0.48, 4.13, -0.11, -17.36, -12, -12.35 };
            CollectionAssert.AreEqual(wait, ds.LoadFromDataFile(path));
        }
    }
}
