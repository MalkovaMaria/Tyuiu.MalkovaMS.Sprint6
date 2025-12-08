using Tyuiu.MalkovaMS.Sprint6.Task6.V8.Lib;

namespace Tyuiu.MalkovaMS.Sprint6.Task6.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string path = @"C:\DataSprint6\InPutDataFileTask6V8.txt";
            string wait = "RizdogMOZpCb GqzgGQOdWpd ztMvvn";
            Assert.AreEqual(wait, ds.CollectTextFromFile(path));
        }
    }
}
