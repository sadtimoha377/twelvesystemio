using System;
using System.IO;

class Program
{
    static void Main()
    {
        string currentDir;
        while (true)
        {
            Console.Write("Enter starting directory: ");
            currentDir = Console.ReadLine();
            if (Directory.Exists(currentDir))
                break;
            Console.WriteLine("Directory does not exist. Try again.");
        }

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine($"Contents of directory: {currentDir}\n");

            var dirs = Directory.GetDirectories(currentDir);
            var files = Directory.GetFiles(currentDir);

            Console.WriteLine($"Directories count: {dirs.Length}");
            Console.WriteLine($"Files count: {files.Length}\n");

            Console.WriteLine("Directories:");
            if (dirs.Length == 0)
                Console.WriteLine("No dirs");
            else
            {
                for (int i = 0; i < dirs.Length; i++)
                {
                    var info = new DirectoryInfo(dirs[i]);
                    Console.WriteLine($"{i + 1}. {info.Name} | Created: {info.CreationTime}");
                }
            }

            Console.WriteLine("\nFiles:");
            if (files.Length == 0)
                Console.WriteLine("No files");
            else
            {
                for (int i = 0; i < files.Length; i++)
                {
                    var info = new FileInfo(files[i]);
                    Console.WriteLine($"{info.Name} | Type: {info.Extension} | Created: {info.CreationTime}");
                }
            }

            Console.WriteLine("\nMenu:");
            Console.WriteLine("1) Create file");
            Console.WriteLine("2) Delete file");
            Console.WriteLine("3) Create folder");
            Console.WriteLine("4) Delete folder");
            Console.WriteLine("5) Go to previous directory");
            Console.WriteLine("6) Enter directory by number");
            Console.WriteLine("7) Enter directory by path");
            Console.WriteLine("8) Exit");
            Console.Write("\nChoose action: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter file name: ");
                    string fileName = Console.ReadLine();
                    string filePath = Path.Combine(currentDir, fileName);
                    Console.WriteLine("Enter text to write to file 'space at the end plz':");
                    string text = "";
                    string line;
                    while ((line = Console.ReadLine()) != "")
                        text += line + Environment.NewLine;
                    File.WriteAllText(filePath, text);
                    break;

                case "2":
                    Console.Write("Enter file name to delete: ");
                    string delFile = Console.ReadLine();
                    string delPath = Path.Combine(currentDir, delFile);
                    if (File.Exists(delPath))
                    {
                        File.Delete(delPath);
                        Console.WriteLine("File deleted.");
                    }
                    else
                        Console.WriteLine("File not found.");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Write("Enter folder name to create: ");
                    string folderName = Console.ReadLine();
                    string folderPath = Path.Combine(currentDir, folderName);
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                        Console.WriteLine("Folder created.");
                    }
                    else
                        Console.WriteLine("Folder already exists.");
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Write("Enter folder name to delete: ");
                    string delFolder = Console.ReadLine();
                    string delFolderPath = Path.Combine(currentDir, delFolder);
                    if (Directory.Exists(delFolderPath))
                    {
                        Directory.Delete(delFolderPath, true);
                        Console.WriteLine("Folder deleted.");
                    }
                    else
                        Console.WriteLine("Folder not found.");
                    Console.ReadKey();
                    break;

                case "5":
                    string parent = Directory.GetParent(currentDir)?.FullName;
                    if (parent != null)
                        currentDir = parent;
                    break;

                case "6":
                    if (dirs.Length == 0)
                    {
                        Console.WriteLine("No directories to enter.");
                        Console.ReadKey();
                        break;
                    }
                    Console.Write("Enter directory number: ");
                    if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= dirs.Length)
                        currentDir = dirs[num - 1];
                    else
                        Console.WriteLine("Invalid number.");
                    Console.ReadKey();
                    break;

                case "7":
                    Console.Write("Enter full path: ");
                    string path = Console.ReadLine();
                    if (Directory.Exists(path))
                        currentDir = path;
                    else
                        Console.WriteLine("Directory does not exist.");
                    Console.ReadKey();
                    break;

                case "8":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
