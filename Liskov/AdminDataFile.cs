using System;
using LSPs;
using IData;
namespace AdminDataFiles;
// public class AdminDataFile(string File) : AccessDataFile(File)
// {
//     public override void ReadFile()
//     {
//         Console.WriteLine($"File {File} is read ");
//     }
//     public override void WriteFile()
//     {
//         Console.WriteLine($"File is written ");
//     }

// }

public class AdminDataFile : IReadFile ,IWriteFile
{
    public void ReadFile(string File)
    {
        Console.WriteLine($"File {File} is read ");
    }
    public void WriteFile(string File)
    {
        Console.WriteLine($"File {File} is Written ");
    }
}