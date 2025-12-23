using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FixedTextEditor
{
    public class TextEditor
    {
        private static string _currentEditFile = "";
        public static string editor_buffer = "";
        public static void ReadFile(string filename)
        {

            try
            {
                string content = File.ReadAllText(filename);
                
                content = content + "\n" + new string(' ', 5);

                _currentEditFile = filename;
                editor_buffer = content;


                Console.Clear();
                UIHelper.PrintBorder("FILE CONTENT");
                Console.WriteLine($"  File: {filename}");
                Console.WriteLine($"  Size: {content.Length} bytes (with padding)");
                UIHelper.PrintSeparator();

                Console.WriteLine(content);

                UIHelper.PrintSeparator();
                Console.WriteLine("\n  File loaded successfully");
            }
            catch (Exception e)
            {
                Console.WriteLine($"\n  Error: {e.Message}\n");
            }
        }

        public static void EditFile()
        {
            if (string.IsNullOrEmpty(_currentEditFile))
            {
                Console.WriteLine("\n  Open file first!");
                return;
            }

            Console.Clear();
            UIHelper.PrintBorder("EDIT FILE");
            Console.WriteLine($"  File: {_currentEditFile}");
            Console.WriteLine($"  Size: {editor_buffer.Length} bytes");
            UIHelper.PrintSeparator();
            Console.WriteLine("\n  Enter new content (EOF on new line to finish):");
            UIHelper.PrintSeparator();

            string new_content = "";
            string line;
            while (true)
            {
                line = Console.ReadLine();
                if (line == null) break;
                if (line == "EOF" || line == "END") break;
                new_content = new_content + line + "\n"; 
            }

            editor_buffer = new_content;

            Console.WriteLine("\n  Content modified (not saved)!");
        }

        public static void SaveFile()
        {
            if (string.IsNullOrEmpty(_currentEditFile))
            {
                Console.WriteLine("\n  No open file!");
                return;
            }

            Console.Clear();
            UIHelper.PrintBorder("SAVE FILE");
            Console.WriteLine($"  File: {_currentEditFile}");
            Console.WriteLine($"  Size: {editor_buffer.Length} bytes");
            UIHelper.PrintSeparator();

            try
            {
                File.WriteAllText(_currentEditFile, editor_buffer);
               
                Console.WriteLine("  File saved successfully!");
            }
            catch (Exception e)
            {
                Console.WriteLine($"  Error: {e.Message}");
            }
        }

        public static void CreateBackup()
        {
            if (string.IsNullOrEmpty(_currentEditFile))
            {
                Console.WriteLine("\n  No open file!");
                return;
            }

            Console.Clear();
            UIHelper.PrintBorder("CREATE BACKUP");
            Console.WriteLine($"  File: {_currentEditFile}");
            UIHelper.PrintSeparator();

            try
            {
                string backup_name = _currentEditFile + ".backup";
                File.WriteAllText(backup_name, editor_buffer);

                Console.WriteLine($"  Backup created: {backup_name}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"  Error: {e.Message}");
            }
        }
    }
}
