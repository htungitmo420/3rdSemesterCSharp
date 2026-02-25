using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.IOSupport;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public class SoundNotification : INotification
{
    private readonly ISoundOutput _soundOutput;
    private readonly IOutput _output;

    public SoundNotification(ISoundOutput soundOutput, IOutput output)
    {
        _soundOutput = soundOutput ?? throw new ArgumentNullException(nameof(soundOutput));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Notify(string message)
    {
        if (message == null)
            ArgumentNullException.ThrowIfNull(message);

        _output.Write($"[SOUND NOTIFICATION] Triggered by: \"{message}\".");

        _soundOutput.Beep(1000, 500);
    }
}
