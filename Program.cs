using System.Text.Json;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace FileExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileExplorerApp a1 = new FileExplorerApp();
            a1.Run();
        }
    }

    class FileExplorerApp
    {
        Stack<string> stack = new Stack<string>();

        string path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] folders;
        string[] files;

        public void Run()
        {
            while (true)
            {
                ShowMainMenu();
            }
        }
        void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n");

            Console.WriteLine("[1] Show Files");
            Console.WriteLine("[2] Show Folders");
            Console.WriteLine("[3] Open Folder");
            Console.WriteLine("[4] Create Folder");
            Console.WriteLine("[5] Delete Folder");
            Console.WriteLine("[6] Move Folder/File");
            Console.WriteLine("[7] Exit\n");
            Console.Write(">: ");

            if (!int.TryParse(Console.ReadLine(), out int ON))
                return;

            SelectOption(ON);


        }
        void SelectOption(int ON)
        {
            if (ON < 1 || ON > 7)
                return;

            switch (ON)
            {
                case 1:
                    Console.Clear();
                    ShowFilesMenu();
                    break;
                case 2:
                    Console.Clear();
                    ShowFoldersMenu();
                    break;
                case 3:
                    Console.Clear();
                    OpenFolder();
                    break;
                case 4:
                    Console.Clear();
                    CreateFolder();
                    break;
                case 5:
                    Console.Clear();
                    DeleteFolder();
                    break;
                case 6:
                    Console.Clear();
                    Move();
                    break;
                case 7:
                    Console.Clear();
                    Environment.Exit(0);
                    break;
            }
        }
        void ShowFiles()
        {
            int i = 1;
            foreach (string file in files)
            {
                Console.WriteLine($"[{i}]: {file}");
                i++;
            }
        }
        void ShowFilesMenu()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n\n\n");

            try { files = Directory.GetFiles(path); }
            catch
            {
                Console.WriteLine("Cannot access file");
                Console.ReadKey();
                return;
            }

            ShowFiles();
            Console.ReadKey();
        }
        void ShowFoldersMenu()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n\n\n");

            ShowFolders();
            Console.ReadKey();

        }
        void ShowFolders(List<string> LocalFolders = null)
        {
            if (LocalFolders == null)
                LocalFolders = new List<string>();

            try { folders = Directory.GetDirectories(path); }
            catch
            {
                Console.WriteLine("Cannot access folder");
                return;
            }


            int i = 1;
            foreach (string folder in folders)
            {
                LocalFolders.Add(folder);
                Console.WriteLine($"[{i}]: {folder}");
                i++;
            }
        }
        string ChooseFolderPath()
        {
            List<string> LocalFolders = new List<string>();

            while (true)
            {
                ShowFolders(LocalFolders);

                Console.WriteLine("[0]: Back ");
                Console.WriteLine("[-1]: MainMenu ");

                Console.Write(">: ");

                if (!int.TryParse(Console.ReadLine(), out int ON))
                    return "";

                if (ON == -1)
                    return "-1";

                if (ON == 0)
                    return "0";

                if (ON > 0 && ON <= LocalFolders.Count)
                    return LocalFolders[ON - 1];
            }
        }
        void OpenFolder()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n\n\n");

            string selected = ChooseFolderPath();

            if (selected == "-1")
                return;

            if (selected == "0")
            {
                if (stack.Count == 0)
                    return;

                path = stack.Pop();
                return;
            }

            if (string.IsNullOrEmpty(selected))
                return;

            stack.Push(path);
            path = selected;
        }
        void CreateFolder()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n\n\n");

            Console.Write($"Folder will create on current path : {path}\n\n");
            Console.Write("Enter the name of the folder: ");
            string FolderName = Console.ReadLine();
            if (string.IsNullOrEmpty(FolderName))
                return;

            Directory.CreateDirectory(Path.Combine(path, FolderName));
            Console.WriteLine("Folder has been created successfully. Press any key to go back...");
            Console.ReadKey();
        }
        void DeleteFolder()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n\n\n");

            try
            {
                string target = ChooseFolderPath();

                if (target == "0" || target == "-1")
                    return;

                Directory.Delete(target, true);
            }
            catch
            {
                Console.WriteLine("Acess denied");
                return;
            }

            Console.WriteLine("Folder has been deleted successfully. Press any key to go back...");
            Console.ReadKey();
        }
        string ChooseDestinationFolder()
        {
            string browsePath = path;
            Stack<string> history = new Stack<string>(stack.Reverse());

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Destination Folder:");
                Console.WriteLine(browsePath + "\n");

                string[] folders = Directory.GetDirectories(browsePath);

                for (int i = 0; i < folders.Length; i++)
                {
                    Console.WriteLine($"[{i + 1}] {Path.GetFileName(folders[i])}");
                }

                Console.WriteLine("\n[0] Back");
                Console.WriteLine("[-1] Select Current Folder");

                Console.Write("\n>: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                    continue;

                if (choice == -1)
                    return browsePath;

                if (choice == 0)
                {
                    if (history.Count > 0)
                        browsePath = history.Pop();

                    continue;
                }

                if (choice >= 1 && choice <= folders.Length)
                {
                    history.Push(browsePath);
                    browsePath = folders[choice - 1];
                }
            }
        }
        void Move()
        {
            Console.Clear();
            Console.WriteLine("Current Path:");
            Console.WriteLine(path + "\n");

            List<string> items = new List<string>();

            string[] folders = Directory.GetDirectories(path);
            string[] files = Directory.GetFiles(path);

            Console.WriteLine("Folders:");

            int index = 1;

            foreach (string folder in folders)
            {
                items.Add(folder);
                Console.WriteLine($"[{index}] {Path.GetFileName(folder)}");
                index++;
            }

            Console.WriteLine("\nFiles:");

            foreach (string file in files)
            {
                items.Add(file);
                Console.WriteLine($"[{index}] {Path.GetFileName(file)}");
                index++;
            }

            Console.Write("\nMove>: ");

            if (!int.TryParse(Console.ReadLine(), out int fromChoice))
                return;

            if (fromChoice < 1 || fromChoice > items.Count)
                return;

            string from = items[fromChoice - 1];

            string destinationFolder = ChooseDestinationFolder();

            string to = Path.Combine(
                destinationFolder,
                Path.GetFileName(from)
            );

            if (string.Equals(
                Path.GetFullPath(from),
                Path.GetFullPath(to),
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Source and destination are the same.");
                Console.ReadKey();
                return;
            }

            try
            {
                if (File.Exists(from))
                    File.Move(from, to);

                else if (Directory.Exists(from))
                    Directory.Move(from, to);

                Console.WriteLine("Moved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}