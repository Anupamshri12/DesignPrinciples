using System;
namespace LSPs;

public class AccessDataFile
{
    public string File{get;set;}
    public AccessDataFile(string File)
    {
        this.File = File;
    }
    public virtual void ReadFile()
    {
        Console.WriteLine($"Base File {File} is being read");
    }
    public virtual void WriteFile()
    {
        Console.WriteLine($"Writing on Base File {File} ");
    }
}