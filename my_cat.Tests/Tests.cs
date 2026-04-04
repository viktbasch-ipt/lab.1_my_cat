using Xunit;
using System.IO;
using System;
using my_cat;

namespace my_cat.Tests;

public class MyCatTests
{
   

    [Fact]
    public void Stdin_With_N_Option_Should_Number_Lines()
    {
        var input = new StringReader("hello\nworld");
        var output = new StringWriter();
        var error = new StringWriter();

        int exitCode = App.Run(new[] { "-n" }, input, output, error);

        Assert.Equal(0, exitCode);
        Assert.Contains("1\thello", output.ToString());
        Assert.Contains("2\tworld", output.ToString());
    }

    [Fact]
    public void Stdin_Without_N_Option_Should_Output_As_Is()
    {
        var input = new StringReader("hello\nworld");
        var output = new StringWriter();
        var error = new StringWriter();

        int exitCode = App.Run(Array.Empty<string>(), input, output, error);

        Assert.Equal(0, exitCode);
        Assert.Equal("hello" + Environment.NewLine + "world" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void Unknown_Option_Should_Return_2_And_Write_To_Stderr()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        int exitCode = App.Run(new[] { "--unknown-option" }, new StringReader(""), output, error);

        Assert.Equal(2, exitCode);
        Assert.Contains("unknown", error.ToString().ToLower());
    }

    [Fact]
    public void NonExistent_File_Should_Write_To_Stderr_And_Return_1()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        int exitCode = App.Run(new[] { "nonexistent_file_123.txt" }, new StringReader(""), output, error);

        Assert.Equal(1, exitCode);
        Assert.Contains("nonexistent_file_123.txt", error.ToString());
    }



    [Fact]
    public void Empty_File_Should_Return_0_And_No_Output()
    {
        string path = "empty_test.txt";
        File.WriteAllText(path, "");
        var output = new StringWriter();

        int exitCode = App.Run(new[] { path }, new StringReader(""), output, new StringWriter());

        Assert.Equal(0, exitCode);
        Assert.Equal("", output.ToString().Trim());
        File.Delete(path);
    } 

    [Fact]
    public void NonEmpty_File_Should_Print_All_Lines()
    {
        string path = "content_test.txt";
        File.WriteAllText(path, "Line 1\nLine 2");
        var output = new StringWriter();

        int exitCode = App.Run(new[] { path }, new StringReader(""), output, new StringWriter());

        Assert.Equal(0, exitCode);
        Assert.Contains("Line 1", output.ToString());
        Assert.Contains("Line 2", output.ToString());
        File.Delete(path);
    }

    [Fact]
    public void Multiple_Files_Should_Have_Continuous_Line_Numbers()
    {
        File.WriteAllText("file1.txt", "A");
        File.WriteAllText("file2.txt", "B");
        var output = new StringWriter();

        int exitCode = App.Run(new[] { "-n", "file1.txt", "file2.txt" }, new StringReader(""), output, new StringWriter());

        Assert.Equal(0, exitCode);
        Assert.Contains("1\tA", output.ToString());
        Assert.Contains("2\tB", output.ToString());

        File.Delete("file1.txt");
        File.Delete("file2.txt");
    }

    [Fact]
    public void Mixed_Valid_And_Invalid_Files_Should_Return_1_And_Print_Valid_Content()
    {
        File.WriteAllText("valid.txt", "Safe data");
        var output = new StringWriter();
        var error = new StringWriter();

        
        int exitCode = App.Run(new[] { "valid.txt", "missing.txt" }, new StringReader(""), output, error);

        Assert.Equal(1, exitCode);
        Assert.Contains("Safe data", output.ToString()); 
        Assert.Contains("missing.txt", error.ToString()); 
        File.Delete("valid.txt");
    }

    [Fact]
    public void Files_Have_Priority_Over_Stdin_When_Both_Present()
    {
        File.WriteAllText("priority.txt", "File Content");
        var stdin = new StringReader("Stdin Content");
        var output = new StringWriter();

        
        int exitCode = App.Run(new[] { "priority.txt" }, stdin, output, new StringWriter());

        Assert.Equal(0, exitCode);
        Assert.Contains("File Content", output.ToString());
        Assert.DoesNotContain("Stdin Content", output.ToString()); 
        File.Delete("priority.txt");
    }
}