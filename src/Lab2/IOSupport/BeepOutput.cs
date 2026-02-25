namespace Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

public class BeepOutput : ISoundOutput
{
    private readonly IOutput? _output;

    public BeepOutput(IOutput? output = null)
    {
        _output = output;
    }

    public void Beep(int frequency, int time)
    {
        if (OperatingSystem.IsWindows())
        {
            Console.Beep(frequency, time);
            return;
        }

        _output?.Write("(Beep not supported on this platform)");
    }
}
