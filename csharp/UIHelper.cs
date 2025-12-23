using System;
using System.Collections.Generic;

namespace FixedTextEditor
{
    //Класс отвечающий за UI
    public static class UIHelper
    {
        
        private static int width = 76; //Переменная отвечающая за длину линии разделения

        public static void PrintBorder(string title = "")
        {
            Console.Write("  ");

            for (int i = 0; i < width; i++) Console.Write("=");
            Console.WriteLine();

            if (!string.IsNullOrEmpty(title))
            {
                int padding = Math.Max(0, (width - title.Length) / 2);
                Console.Write("  |");
                for (int i = 0; i < padding; i++) Console.Write(" ");
                Console.Write(title);
                for (int i = padding + title.Length; i < width; i++) Console.Write(" ");
                Console.WriteLine("|");
                Console.Write("  ");
                for (int i = 0; i < width; i++) Console.Write("=");
                Console.WriteLine();
                
            }
        }

        public static void PrintSeparator()
        {
            Console.Write("  ");
            for (int i = 0; i < width; i++) Console.Write("-");
            Console.WriteLine();
        }

        public static void PrintFileTableHeader()
        {
            Console.Write("  " + "N".PadRight(4));
            Console.Write("Name".PadRight(40));
            Console.Write("Size".PadRight(15));
            Console.WriteLine("Type");
            PrintSeparator();
        }

        public static void PrintFileRow(int index, string name, bool isDir, long size)
        {
            Console.Write("  " + index.ToString().PadRight(4));

            string displayName = name;
            if (name.Length > 36)
            {
                displayName = name.Substring(0, 33) + "...";
            }

            
            Console.Write(displayName.PadRight(40) + " ");

            if (isDir)
            {
                Console.Write("-".PadRight(15));
                Console.WriteLine("Folder");
            }
            else
            {
                string sizeStr = "";
                try
                {
                    if (size < 1024)
                    {
                        sizeStr = size.ToString() + " B";
                    }
                    else if (size < 1024 * 1024)
                    {
                        sizeStr = (size / 1024).ToString() + " KB";
                    }
                    else
                    {
                        sizeStr = (size / (1024 * 1024)).ToString() + " MB";
                    }
                }
                catch (Exception e) 
                {
                    Console.WriteLine($"  Error: {e.Message}");
                    sizeStr = "?"; 
                }

                Console.Write(sizeStr.PadRight(15));
                Console.WriteLine("File");
            }
        }

        public static void DisplayMainMenu()
        {
            PrintBorder("MAIN MENU");
            Console.WriteLine(
                """
                  1.  Read file
                  2.  Edit file
                  3.  Save file
                  4.  Search in file
                  5.  Delete file
                  6.  Create new file
                  7.  Go to folder
                  8.  Copy file
                  9.  Rename file
                  10. File analysis
                  11. Backup
                """
             );

            PrintSeparator();
            Console.WriteLine("  99. Exit");
            PrintBorder();
        }

        public static void DisplayFileList(string _currentDirectory, List<string> _currentFiles)
        {
            PrintBorder("SODERZHIMOE KATALOGA");
            Console.WriteLine($"  Path: {_currentDirectory}");
            Console.WriteLine($"  Elements: {_currentFiles.Count}");
            PrintSeparator();

            if (_currentFiles.Count == 0)
            {
                Console.WriteLine("  Folder is empty");
                PrintSeparator();
                return;
            }

            PrintFileTableHeader();

            for (int i = 0; i < _currentFiles.Count; i++)
            {
                string full_path = Path.Combine(_currentDirectory, _currentFiles[i]);
                bool isDir = false;
                long size = 0;

                if (Directory.Exists(full_path))
                {
                    isDir = true;
                }
                else if (File.Exists(full_path))
                {
                    try
                    {
                        size = new FileInfo(full_path).Length;
                    }
                    catch
                    {
                        size = 0;
                    }
                }

                PrintFileRow(i + 1, _currentFiles[i], isDir, size);
            }

            PrintSeparator();
        }
    }
}
