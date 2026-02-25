namespace Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

public class FileOuputWriter : IFileWriter
{
    public void WriteToFile(string path, string content)
    {
        string? directoryName = Path.GetDirectoryName(path);
        if (directoryName != null)
        {
            Directory.CreateDirectory(directoryName);
        }

        File.AppendAllText(path, content + Environment.NewLine);
    }
}