using System;
using System.Collections.Generic;
using System.IO;

namespace FixedTextEditor
{
    
    public class FileManager
    {

        public static void DeleteFile(string filepath)
        {
            if (Directory.Exists(filepath))
            {
                Console.WriteLine("  This is a folder!");
                return;
            }
            try
            {
                File.Delete(filepath);
                Console.WriteLine("\n  File deleted!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"\n  Error: {e.Message}\n");
            }
        }

        public static void CopyFile(string source)
        {
            if (Directory.Exists(source))
            {
                Console.WriteLine("  This is a folder!");
                return;
            }

            string dest = source + ".copy";

            try
            {
                string content = File.ReadAllText(source);
                File.WriteAllText(dest, content);
                Console.WriteLine("\n  File copied!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"\n  Error: {e.Message}\n");
            }
        }

        public static void RenameFile(string _currentDirectory, string oldPath)
        {

            Console.Write("  Enter new name: ");
            string newName = Console.ReadLine();

            if (string.IsNullOrEmpty(newName))
            {
                Console.WriteLine("  Empty filename!");
                return;
            }

            string newPath = Path.Combine(_currentDirectory, newName);

            try
            {
                File.Move(oldPath, newPath, overwrite: false);
                Console.WriteLine("  File renamed!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"  Error: {e.Message}");
            }
        }

        public static void CreateFile(string _currentDirectory)
        {

            Console.Write("\n  Enter filename: ");
            string filename = Console.ReadLine();

            if (string.IsNullOrEmpty(filename))
            {
                Console.WriteLine("  Empty filename!");
                return;
            }

            string filepath = Path.Combine(_currentDirectory, filename);

            try
            {
                File.WriteAllText(filepath, "");
                Console.WriteLine("  File created!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"  Error: {e.Message}");
            }
        }
    }
}
