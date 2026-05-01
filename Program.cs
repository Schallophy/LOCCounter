namespace LOCCounter;

class Program
{
    static void Main(string[] args)
    {
        if (args.Contains("-h") || args.Contains("--help"))
        {
            Usage();
            Environment.Exit(1);
        }

        string dirPath = args[0];
        if (!Directory.Exists(dirPath))
        {
            Console.WriteLine($"Error: Directory '{dirPath}' does not exist.");
            Environment.Exit(-1);
        }

        if (args.Length < 1)
        {
            Usage();
            Environment.Exit(1);
        }

        // Parse include and exclude patterns
        var includePatterns = new List<string>();
        var excludePatterns = new List<string>();

        if (args.Contains("-i") || args.Contains("--include"))
        {
            if (args.Contains("-i") && args.Contains("--include"))
            {
                Console.WriteLine("Error: Cannot use both -i and --include options.");
                Environment.Exit(-1);
            }

            int includeIndex;
            if (args.Contains("-i"))
            {
                includeIndex = Array.IndexOf(args, "-i");
            }
            else
            {
                includeIndex = Array.IndexOf(args, "--include");
            }

            if (args[includeIndex + 1].StartsWith('-') || includeIndex + 1 >= args.Length)
            {
                Console.WriteLine("Error: No include patterns specified after the include option.");
                Usage();
                Environment.Exit(-1);
            }

            for (int i = includeIndex + 1; i < args.Length && !args[i].StartsWith("-"); i++)
            {
                includePatterns.Add(args[i]);
            }
        }

        if (args.Contains("-e") || args.Contains("--exclude"))
        {
            if (args.Contains("-e") && args.Contains("--exclude"))
            {
                Console.WriteLine("Error: Cannot use both -e and --exclude options.");
                Environment.Exit(-1);
            }

            int excludeIndex;
            if (args.Contains("-e"))
            {
                excludeIndex = Array.IndexOf(args, "-e");
            }
            else
            {
                excludeIndex = Array.IndexOf(args, "--exclude");
            }

            if (args[excludeIndex + 1].StartsWith('-') || excludeIndex + 1 >= args.Length)
            {
                Console.WriteLine("Error: No exclude patterns specified after the exclude option.");
                Usage();
                Environment.Exit(-1);
            }

            for (int i = excludeIndex + 1; i < args.Length && !args[i].StartsWith("-"); i++)
            {
                excludePatterns.Add(args[i]);
            }
        }

        // Get all files in the directory recursively
        List<string> files = Directory.GetFiles(dirPath, "*", SearchOption.AllDirectories).ToList();

        // Filter files based on include and exclude patterns
        int totalLoc = 0;
        foreach (var file in files)
        {
            if (excludePatterns.Any(pattern => file.Contains(pattern)))
            {
                continue;
            }

            if (includePatterns.Count == 0 || includePatterns.Any(pattern => file.Contains(pattern)))
            {
                int lineCount = CountLinesOfCode(file);
                Console.WriteLine($"{lineCount}\t{file}");
                totalLoc += lineCount;
            }
        }
        Console.WriteLine($"\n{totalLoc}\tTotal");
    }

    static void Usage()
    {
        Console.WriteLine("Usage: LOCCounter <directory>");
        Console.WriteLine("Options:");
        Console.WriteLine("  -h, --help                 Show this help message");
        Console.WriteLine("  -i, --include <pattern>    Include files or directories containing the pattern (e.g., *.cs)");
        Console.WriteLine("  -e, --exclude <pattern>    Exclude files or directories containing the pattern (e.g., *.test.cs)");
    }

    static int CountLinesOfCode(string filePath)
    {
        int loc = 0;
        foreach (var line in File.ReadLines(filePath))
        {
            loc++;
        }
        return loc;
    }
}
