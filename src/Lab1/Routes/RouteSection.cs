using Itmo.ObjectOrientedProgramming.Lab1.Trains;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public abstract class RouteSection
{
    public abstract double PathDistance { get; }

    public abstract TraversalResult TraverseSection(Train train);

    protected TraversalResult ValidateTrain(Train train)
    {
        return train == null
            ? TraversalResult.Fail("Train cannot be null.")
            : TraversalResult.Success(0);
    }

    protected TraversalResult ValidateSpeed(Train train, double speedLimit)
    {
        if (train.Speed > speedLimit)
            return TraversalResult.Fail($"Train exceeded speed limit of {speedLimit}.");

        return TraversalResult.Success(0);
    }
}