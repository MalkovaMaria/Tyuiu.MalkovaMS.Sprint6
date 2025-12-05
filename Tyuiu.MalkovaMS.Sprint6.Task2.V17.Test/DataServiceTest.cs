namespace Tyuiu.MalkovaMS.Sprint6.Task2.V17.Lib;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidGetMassFunction()
    {
        DataService ds = new DataService();
        int start = -5;
        int end = 5;
        int len = end - start + 1;
        double[] wait = new double[len];
        wait[0] = 4.67;
        wait[1] = 0.43;
        wait[2] = -8.26;
        wait[3] = -9.87;
        wait[4] = -3.98;
        wait[5] = 1.00;
        wait[6] = 0.02;
        wait[7] = -1.87;
        wait[8] = 3.74;
        wait[9] = 16.43;
        wait[10] = 24.67;
        CollectionAssert.AreEqual(wait, ds.GetMassFunction(start, end));
    }
}
