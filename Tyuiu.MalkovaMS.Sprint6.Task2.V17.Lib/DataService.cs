using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MalkovaMS.Sprint6.Task2.V17.Lib
{
    public class DataService : ISprint6Task2V17
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                res[count] = Math.Round(Math.Cos(x) + (4*x)/2 - Math.Sin(x) * 3*x, 2);
                count++;
            }
            return res;
        }
    }
}
