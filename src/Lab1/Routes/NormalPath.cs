using Itmo.ObjectOrientedProgramming.Lab1.Trains;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class NormalPath : RouteSection
{
    public override double PathDistance { get; }

    public NormalPath(double distance)
    {
        PathDistance = distance > 0 ? distance : 0;
    }

    public override TraversalResult TraverseSection(Train train)
    {
        TraversalResult validation = ValidateTrain(train);
        if (!validation.IsSuccess)
            return validation;

        if (train.Speed <= 0)
            return TraversalResult.Fail("Train speed must be positive to continue.");

        (bool success, double time) = train.SimulateTravel(PathDistance);

        return success
            ? TraversalResult.Success(time, "Train traversed normal path successfully")
            : TraversalResult.Fail("Train failed to traverse normal path.");
    }
}