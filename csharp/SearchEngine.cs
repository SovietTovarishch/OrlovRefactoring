using System;
using System.Collections.Generic;

namespace FixedTextEditor
{
    public class SearchEngine
    {
        private static List<string> _search_results = new List<string>();
        public static void SearchInFile(string buffer)
        {
            
            if (string.IsNullOrEmpty(buffer))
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

            _search_results.Clear();
            

            for (int i = 0; i < buffer.Length; i++)
            {
                var sub = buffer.Substring(i, Math.Min(query.Length, buffer.Length - i));
                if (sub == query)
                {
                    _search_results.Add(i.ToString());
                }

            }

            Console.Clear();

            UIHelper.PrintBorder("SEARCH RESULTS");

            Console.WriteLine($"  Query: '{query}'");
            Console.WriteLine($"  Found: {_search_results.Count}");

            UIHelper.PrintSeparator();

            if (_search_results.Count == 0)
            {
                Console.WriteLine("  Not found");
            }
            else
            {
                for (int pos = 0; pos < _search_results.Count && pos < 20; pos++)
                {
                    Console.WriteLine($"  {pos + 1}. Position {_search_results[pos]}");
                }

                if (_search_results.Count > 20)
                {
                    Console.WriteLine($"  ... and {_search_results.Count - 20} more");
                }
            }
            UIHelper.PrintSeparator();
        }
    }
}
