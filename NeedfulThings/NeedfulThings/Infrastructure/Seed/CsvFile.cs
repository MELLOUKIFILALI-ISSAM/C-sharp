using System.Text;

namespace BookStore.Infrastructure.Seed;

public static class CsvFile
{
    public static List<string[]> Read(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Infrastructure", "Seed", "Data", fileName);
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        List<string[]> rows = new List<string[]>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line.Trim().Length == 0)
            {
                continue;
            }

            rows.Add(line.Split(','));
        }

        return rows;
    }
}