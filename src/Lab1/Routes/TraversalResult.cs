namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public record TraversalResult(bool IsSuccess, double Time, string? Message = null)
{
    public static TraversalResult Success(double time, string? message = null)
    {
        return new(true, time, message);
    }

    public static TraversalResult Fail(string? message = null, double elapsedTime = 0)
    {
        return new(false, elapsedTime, message);
    }
}