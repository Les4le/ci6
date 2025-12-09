using ConsoleApp2;
using System.Text.RegularExpressions;

namespace ConsoleApp2
{

    internal class Program
    {
        static void Main(string[] args)
        {
            PoemCollection collection = new PoemCollection();
            Console.WriteLine("Enter Path Please: ");
            string path = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("\n {-[-{ Menu }-]-}");
                Console.WriteLine("1. Add Poema.");
                Console.WriteLine("2. Remove Poema.");
                Console.WriteLine("3. Show all poemas.");
                Console.WriteLine("4. Search (Regular Expressions)");
                Console.WriteLine("5. Save as.");
                Console.WriteLine("6. Export from file.");
                Console.WriteLine("0. Quit.");
                Console.Write("Its time to choose...");

                switch (Console.ReadLine())
                {
                    case "1":
                        Add(collection);
                        break;

                    case "2":
                        Console.WriteLine("Type title to remove: ");
                        bool removed = collection.RemovePoem(Console.ReadLine());

                        Console.WriteLine(removed ? "Removed!" : "Not Found...");
                        break;

                    case "3":
                        collection.PrintAll();
                        break;

                    case "4":
                        Console.Write("Type regular expression");
                        var results = collection.Search(Console.ReadLine());
                        results.ForEach(r => Console.WriteLine(r));
                        break;

                    case "5":
                        collection.SaveToFile(path);

                        Console.WriteLine("Saved!");
                        break;

                    case "6":
                        collection.LoadFromFile(path);
                        Console.WriteLine("Successfully loaded!");
                        break;
                    case "0":
                        return;

                    default:

                        Console.WriteLine("wrong...");
                        break;
                }
            }
        }
        static void Add(PoemCollection collection)
        {
            Poem poem = new Poem();

            Console.Write("Title: ");
            poem.Title = Console.ReadLine();
            Console.Write("Author: ");
            poem.Author = Console.ReadLine();
            Console.Write("Year: ");
            poem.Year = int.Parse(Console.ReadLine());
            Console.Write("Topic: ");
            poem.Topic = Console.ReadLine();
            Console.Write("Text:\n");
            poem.Text = Console.ReadLine();
            collection.AddPoem(poem);
            Console.WriteLine("Added");



        }
    }
}