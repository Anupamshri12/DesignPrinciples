using System;
namespace IData;
public interface IReadFile
{
    void ReadFile(string File);
}
public interface IWriteFile
{
    void WriteFile(string File);
}