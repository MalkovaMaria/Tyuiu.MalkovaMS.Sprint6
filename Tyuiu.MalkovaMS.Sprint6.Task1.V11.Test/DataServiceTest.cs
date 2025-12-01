namespace Tyuiu.MalkovaMS.Sprint6.Task1.V11.Lib;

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
        wait[0] = -15.4;
        wait[1] = -13.31;
        wait[2] = -11.36;
        wait[3] = -8.00;
        wait[4] = -2.62;
        wait[5] = 1.83;
        wait[6] = 4.49;
        wait[7] = 6.78;
        wait[8] = 10.58;
        wait[9] = 17.38;
        wait[10] = 23.76;
        CollectionAssert.AreEqual(wait, ds.GetMassFunction(start, end));
    }
}
