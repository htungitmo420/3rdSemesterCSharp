using Itmo.ObjectOrientedProgramming.Lab2.Core.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormattingArchiver : IArchiver
{
    private readonly IMessageFormatter _formatter;
    private readonly string _outputPath;
    private readonly IFileWriter _fileWriter;

    public FormattingArchiver(IMessageFormatter formatter, string outputPath, IFileWriter fileWriter)
    {
        _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        _outputPath = outputPath ?? throw new ArgumentNullException(nameof(outputPath));
        _fileWriter = fileWriter ?? throw new ArgumentNullException(nameof(fileWriter));
    }

    public void Archive(Message message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        string formatted = _formatter.Format(message);
        _fileWriter.WriteToFile(_outputPath, formatted);
    }
}