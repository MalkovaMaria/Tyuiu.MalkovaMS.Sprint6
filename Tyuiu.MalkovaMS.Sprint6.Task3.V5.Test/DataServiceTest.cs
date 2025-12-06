using System.Numerics;
using Tyuiu.MalkovaMS.Sprint6.Task3.V5.Lib;
namespace Tyuiu.MalkovaMS.Sprint6.Task3.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix = new int[5, 5] { { 30, -20, 7, -8, 9},
                                            { 32, 17, -14, -7, 33},
                                            { 19, -19, -13, 14, -20},
                                            { 11, 30, -1, 26, 6},
                                            { 30, -15, -20, -5, 15} };
            int[,] res = new int[5, 5] {    { 30, -20, -20, -8, 9},
                                            { 32, 17, -14, -7, 33},
                                            { 19, -19, -13, 14, -20},
                                            { 11, 30, -1, 26, 6},
                                            { 30, -15, 7, -5, 15} };
            CollectionAssert.AreEqual(res, ds.Calculate(matrix));

        }
    }
}
