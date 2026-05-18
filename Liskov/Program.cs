using System;
using LSPs;

using AdminDataFiles;
using ReadOnly;
using IData;
public class Program
{
    public static void Main(string[] args)
    {
        //This is Liskov substitution principle which states that 
        //Subclass must replace the base class without affecting the program/correctness of program.
        //The subclass should work similar and expects same working as base class.
        //Other wise violations can occurs.
        //Helps in modularity/Reusibilty /testcases enhancement.
        //We have this accessdatafile which is base class and then two concrete classes
        //Admin which replaces the base class methods but Readonly cannot have same behaviour
        // as it throws the exception in writefile(methods);
        //So we must use interfaces/abstract so that subclass should use proper methods of there needs.
        // ReadOnlyFileData data = new ReadOnlyFileData("newfile101");
        // data.WriteFile();

        IReadFile filereader = new AdminDataFile();
        filereader.ReadFile("system.txt");

        IReadFile filereader1 = new ReadOnlyFileData();
        filereader1.ReadFile("system1.txt");

    }
}