using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MalkovaMS.Sprint6.Task6.V8.Lib
{
    public class DataService : ISprint6Task6V8
    {
        public string CollectTextFromFile(string path)
        {
            string str = "z";
            string resStr = "";
            
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(' ');
                    foreach (string word in words)
                    {
                        if (word.Contains(str))
                        {
                            if (resStr.Length > 0)
                            {
                                resStr += " ";
                            }
                            resStr += word;
                        }
                    }
                }
            }
            return resStr;
        }
    }
}
