using System;
using System.IO;

class Program
{
    static string GetReversedFilePath(string originalPath)
    {
        string directory = Path.GetDirectoryName(originalPath) ?? "";
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalPath);
        string extension = Path.GetExtension(originalPath);

        string newFileName = $"{fileNameWithoutExtension}_reversed{extension}";
        return Path.Combine(directory, newFileName);
    }

    static void Main()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("========================================");
        Console.WriteLine("        File Content Reverser");
        Console.WriteLine("========================================\n");
        Console.ResetColor();

        Console.Write("Enter the path to the text file: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        string filePath = Console.ReadLine();

        while (!File.Exists(filePath))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Error! File does not exist. Please enter a valid file path: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            filePath = Console.ReadLine();
        }
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nProcessing file...\n");
        Console.ResetColor();

        try
        {
            string content = File.ReadAllText(filePath);

            char[] charArray = content.ToCharArray();
            Array.Reverse(charArray);
            string reversedContent = new string(charArray);

            string newFilePath = GetReversedFilePath(filePath);
            File.WriteAllText(newFilePath, reversedContent);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- Application Statistics ---");
            Console.WriteLine("File successfully reversed and saved!");
            Console.WriteLine($"Original file: {filePath}");
            Console.WriteLine($"New file:      {newFilePath}");
            Console.WriteLine($"Total characters processed: {content.Length}\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("--- Reversed Content Preview ---");
            Console.ResetColor();

            if (reversedContent.Length == 0)
            {
                Console.WriteLine("[The file is empty]");
            }
            else if (reversedContent.Length <= 50)
            {
                Console.WriteLine(reversedContent);
            }
            else
            {
                Console.WriteLine(reversedContent.Substring(0, 50) + " ... (open the file to see the rest)");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nAn error occurred: {ex.Message}");
        }
        finally
        {
            Console.ResetColor();
        }

        Console.WriteLine("\nPress any key to exit the program...");
        Console.ReadKey();
    }
}
