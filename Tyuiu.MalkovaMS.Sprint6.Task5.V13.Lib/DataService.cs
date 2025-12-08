using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MalkovaMS.Sprint6.Task5.V13.Lib
{
    public class DataService : ISprint6Task5V13
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            double[] numbers = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                numbers[i] = double.Parse(lines[i]);

            }
            double[] result = numbers.Where(n => n < 10).ToArray();
            return result;
        }
    }
}
