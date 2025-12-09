using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class PoemCollection
    {
        private List<Poem> poems = new List<Poem>();

        public void AddPoem(Poem p)
        {
            poems.Add(p);
        }

        public bool RemovePoem(string title)
        {
            var poem = poems.FirstOrDefault(p => p.Title == title);
            if (poem != null)
            {
                poems.Remove(poem);
                return true;
            }
            return false;
        }

        public List<Poem> Search(string pattern)
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            return poems.Where(p => regex.IsMatch(p.Title) ||
            regex.IsMatch(p.Author) ||
            regex.IsMatch(p.Text) ||
            regex.IsMatch(p.Topic)).ToList();
        }

        public void PrintAll()
        {
            if (poems.Count == 0)
            {
                Console.WriteLine("Collection empy");
                return;
            }

            foreach (var p in poems)
            {
                Console.WriteLine(p);
            }
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (var p in poems)
                {
                    sw.WriteLine("[Poem]");
                    sw.WriteLine(p.Title);
                    sw.WriteLine(p.Author);
                    sw.WriteLine(p.Year);
                    sw.WriteLine(p.Topic);
                    sw.WriteLine(p.Text.Replace("\n", "\\n"));
                    sw.WriteLine("[Fin']");
                }
            }
        }

        public void LoadFromFile(string path)
        {
            poems.Clear();

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line == "[Poem]")
                    {
                        Poem p = new Poem();
                        p.Title = sr.ReadLine();
                        p.Author = sr.ReadLine();
                        p.Year = int.Parse(sr.ReadLine());
                        p.Topic = sr.ReadLine();
                        p.Text = sr.ReadLine().Replace("\\n", "\n");
                        sr.ReadLine();
                        poems.Add(p);
                    }
                }
            }
        }
    }

}
