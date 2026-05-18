using System;
using LSPs;
using IData;
namespace ReadOnly;

// public class ReadOnlyFileData(string file) : AccessDataFile(file)
// {
//     public override void ReadFile()
//     {
//         Console.WriteLine($"Readonly File {file} is read");
//     }

//     public override void WriteFile()
//     {
//         throw new Exception("Cannot write on this");
//     }
// }

public class ReadOnlyFileData : IReadFile
{
    public void ReadFile(string File)
    {
        Console.WriteLine($"File {File} is read");
    }
}