using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace WordCards
{
    public class WordCollection : Collection<WordItem>
    {
        public void LoadFromStringArray(string[] lines)
        {
            this.Clear();
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                WordItem item = new WordItem(line);
                if (item.Word != null)
                    this.Add(item);
            }
        }

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.Unicode))
            {
                foreach (WordItem item in this)
                {
                    writer.WriteLine(item.ToLineString());
                }
            }
        }
    }
}
