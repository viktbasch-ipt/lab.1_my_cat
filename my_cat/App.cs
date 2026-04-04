using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace my_cat;

public static class App
{
    public static int Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr)
    {
        bool numberLines = false;
        var files = new List<string>();

        foreach (var arg in args)
        {
            if (arg.StartsWith("-") && arg.Length > 1)
            {
                if (arg == "-n")
                {
                    numberLines = true;
                }
                else
                {
                    stderr.WriteLine($"unknown option: {arg}");
                    return 2;
                }
            }
            else
            {
                files.Add(arg);
            }
        }

        int exitCode = 0;
        int lineNumber = 1;

        if (files.Count == 0)
        {
            ProcessInput(stdin, stdout, numberLines, ref lineNumber);
        }
        else
        {
            
            foreach (var file in files)
            {
                if (!File.Exists(file))
                {
                    stderr.WriteLine($"my_cat: {file}: No such file or directory");
                    exitCode = 1; 
                    continue;
                }

                try
                {
                    using var reader = new StreamReader(file);
                    ProcessInput(reader, stdout, numberLines, ref lineNumber);
                }
                catch (Exception ex)
                {
                    stderr.WriteLine($"my_cat: {file}: {ex.Message}");
                    exitCode = 1;
                }
            }
        }

        return exitCode;
    }

    private static void ProcessInput(TextReader reader, TextWriter writer, bool numberLines, ref int lineNumber)
    {
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (numberLines)
            {
                
                writer.WriteLine($"{lineNumber,6}\t{line}");
                lineNumber++;
            }
            else
            {
                writer.WriteLine(line);
            }
        }
    }
}
