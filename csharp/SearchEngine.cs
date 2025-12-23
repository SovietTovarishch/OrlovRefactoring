using System;
using System.Collections.Generic;

namespace FixedTextEditor
{
    public class SearchEngine
    {
        public static void SearchInFile(string fileContent)
        {
            List<string> searchResults = new List<string>();
            if (string.IsNullOrEmpty(fileContent))
            {
                Console.WriteLine("\n  Open file first!");
                return;
            }

            Console.Clear();
            UIHelper.PrintBorder("SEARCH");

            Console.Write("\n  Enter search query: ");
            string query = Console.ReadLine();

            if (string.IsNullOrEmpty(query))
            {
                Console.WriteLine("\n  Empty query!");
                return;
            }
            

            for (int i = 0; i < fileContent.Length; i++)
            {
                var sub = fileContent.Substring(i, Math.Min(query.Length, fileContent.Length - i));
                if (sub == query)
                {
                    searchResults.Add(i.ToString());
                }

            }

            Console.Clear();

            UIHelper.PrintBorder("SEARCH RESULTS");

            Console.WriteLine($"  Query: '{query}'");
            Console.WriteLine($"  Found: {searchResults.Count}");

            UIHelper.PrintSeparator();

            if (searchResults.Count == 0)
            {
                Console.WriteLine("  Not found");
            }
            else
            {
                for (int pos = 0; pos < searchResults.Count && pos < 20; pos++)
                {
                    Console.WriteLine($"  {pos + 1}. Position {searchResults[pos]}");
                }

                if (searchResults.Count > 20)
                {
                    Console.WriteLine($"  ... and {searchResults.Count - 20} more");
                }
            }
            UIHelper.PrintSeparator();
        }
    }
}
