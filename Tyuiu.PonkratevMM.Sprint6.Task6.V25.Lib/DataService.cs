using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PonkratevMM.Sprint6.Task6.V25.Lib
{
    public class DataService : ISprint6Task6V25
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string> result = new List<string>();

            foreach (string line in lines)
            {
                string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words)
                {
                    if (word.IndexOf('E') >= 0 || word.IndexOf('e') >= 0)
                    {
                        result.Add(word);
                    }
                }
            }

            return string.Join(" ", result);
        }
    }
}