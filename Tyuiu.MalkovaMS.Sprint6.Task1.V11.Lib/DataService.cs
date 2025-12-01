using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MalkovaMS.Sprint6.Task1.V11.Lib
{
    public class DataService : ISprint6Task1V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                res[count] = Math.Round((5*x + 2.5) / (Math.Sin(x) + 3) + 2*x + Math.Cos(x), 2);
                count++;
            }
            return res;
        }
    }
}
