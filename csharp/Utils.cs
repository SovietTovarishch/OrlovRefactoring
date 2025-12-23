using System;
using System.Collections.Generic;
using System.IO;

namespace FixedTextEditor
{
    //Класс с впомогательными функциями
    public class Utils
    {
        //Получение сортированного списка файлов
        public static List<string> GetSortedFiles(string _currentDirectory)
        {

            List<string> sortedFiles = new List<string>();

            var dirInfo = new DirectoryInfo(_currentDirectory);

            foreach (var entry in dirInfo.GetFileSystemInfos())
            {
                var name = Path.GetFileName(entry.FullName);
                sortedFiles.Add(name);
            }

            sortedFiles.Sort();

            return sortedFiles;
        }

        public static void AnalyzeFileProperties(string filepath)
        {
            if (Directory.Exists(filepath))
            {
                Console.WriteLine("  This is a folder!");
                return;
            }

            try
            {
                Console.Clear();
                UIHelper.PrintBorder("FILE ANALYSIS");

                var size = new FileInfo(filepath).Length;
                string content = File.ReadAllText(filepath);
                int lines = content.Split('\n').Length;

                Console.WriteLine($"  Name: {new FileInfo(filepath).Name}");
                Console.WriteLine($"  Size: {size} bytes");
                Console.WriteLine($"  Lines: {lines}");
                UIHelper.PrintSeparator();
            }
            catch (Exception e)
            {
                Console.WriteLine($"  Error: {e.Message}");
            }
        }
        //Установка просматриваемой папки
        public static string NavigateDirectory(string _currentDirectory)
        {
            Console.Write("\n  Enter path (.. for parent): ");
            string newdir = Console.ReadLine();

            if (newdir == "..")
            {
                return ".";
            }
            else if (!string.IsNullOrEmpty(newdir))
            {
                string testPath = Path.Combine(_currentDirectory, newdir);
                if (Directory.Exists(testPath))
                {
                    Console.WriteLine($"  Changed to: {testPath}");
                    return testPath;
                }
                else
                {
                    Console.WriteLine("  Folder not found!");
                }
            }
            return _currentDirectory;
        }

        public static string? FileSelection(string _currentDirectory, List<string> _currentFiles)
        {
            if (_currentFiles.Count == 0)
            {
                Console.WriteLine("\n  Folder is empty!");
                return null;
            }

            Console.Write("\n  Choose file number: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
                return null;

            if (choice < 1 || choice > _currentFiles.Count)
            {
                Console.WriteLine("  Invalid choice!");
                return null;
            }

            string filename = Path.Combine(_currentDirectory, _currentFiles[choice - 1]);

            return filename;
        }
    }
}
