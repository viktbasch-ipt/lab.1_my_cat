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
        Assert.True(string.IsNullOrEmpty(error.ToString()));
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
        Assert.True(string.IsNullOrEmpty(error.ToString()));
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
}