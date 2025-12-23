namespace FixedTextEditor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int choice = 0;

            string _currentDirectory = ".";
            List<string> _currentFiles;
            string? selectedFile;

            while (choice != 99)
            {
                Console.Clear();

                _currentFiles = Utils.GetSortedFiles(_currentDirectory);

                UIHelper.DisplayFileList(_currentDirectory, _currentFiles);

                UIHelper .DisplayMainMenu();

                Console.Write("\n  Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

                switch (choice)
                {
                    case 1:

                        selectedFile = Utils.FileSelection(_currentDirectory, _currentFiles);
                        if (selectedFile != null)
                            TextEditor.ReadFile(selectedFile);

                        break;
                    case 2:

                        TextEditor.EditFile();

                        break;
                    case 3:

                        TextEditor.SaveFile();

                        break;
                    case 4:

                        SearchEngine.SearchInFile(TextEditor.editor_buffer);

                        break;
                    case 5:

                        selectedFile = Utils.FileSelection(_currentDirectory, _currentFiles);
                        if (selectedFile != null) 
                            FileManager.DeleteFile(selectedFile);

                        break;
                    case 6:

                        FileManager.CreateFile(_currentDirectory);

                        break;
                    case 7:

                        _currentDirectory = Utils.NavigateDirectory(_currentDirectory);

                        break;
                    case 8:

                        selectedFile = Utils.FileSelection(_currentDirectory, _currentFiles);
                        if (selectedFile != null) 
                            FileManager.CopyFile(selectedFile);

                        break;
                    case 9:

                        selectedFile = Utils.FileSelection(_currentDirectory, _currentFiles);
                        if (selectedFile != null) 
                            FileManager.RenameFile(_currentDirectory, selectedFile);

                        break;
                    case 10:

                        selectedFile = Utils.FileSelection(_currentDirectory, _currentFiles);
                        if (selectedFile != null) 
                            Utils.AnalyzeFileProperties(selectedFile);

                        break;
                    case 11:

                        TextEditor.CreateBackup();

                        break;
                    case 99:
                        Console.Clear();
                        Console.WriteLine("\n\n");
                        UIHelper.PrintBorder("ВЫХОД");
                        Console.WriteLine("  Спасибо за использование Грязного Редактора!");
                        Console.WriteLine("  До свидания!");
                        UIHelper.PrintBorder();
                        Console.WriteLine("\n\n");
                        break;
                    default:
                        Console.WriteLine("\n  ❌ Неверный выбор! Попробуйте снова.");
                        break;
                }

                if (choice != 99)
                {
                    Console.Write("\n  Нажмите Enter для продолжения...");
                    Console.ReadLine();
                }
            }
        }

    }
}
