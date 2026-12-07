using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.StryzhakMA.Sprint6.Task6.V8.Lib
{
    public class DataService : ISprint6Task6V8
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\n', '\r', '.', ',', ';', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder result = new StringBuilder();

            foreach (string word in words)
            {
                if (word.Contains("z") || word.Contains("Z"))
                {
                    result.Append(word + " ");
                }
            }

            return result.ToString().Trim();
        }
    }
}
