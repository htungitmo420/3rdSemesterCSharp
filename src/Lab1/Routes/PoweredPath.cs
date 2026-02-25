using Itmo.ObjectOrientedProgramming.Lab1.Trains;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class PoweredPath : RouteSection
{
    private readonly double _force;
    private readonly double _speedLimit;

    public override double PathDistance { get; }

    public PoweredPath(double distance, double force, double speedLimit)
    {
        PathDistance = distance > 0 ? distance : 0;
        _force = force;
        _speedLimit = speedLimit;
    }

    public override TraversalResult TraverseSection(Train train)
    {
        TraversalResult validation = ValidateTrain(train);
        if (!validation.IsSuccess)
            return validation;

        validation = ValidateSpeed(train, _speedLimit);
        if (!validation.IsSuccess)
            return validation;

        if (!train.ApplyForce(_force))
            return TraversalResult.Fail("Train could not apply force on powered path.");

        // Re-validate to ensure that acceleration did not push the train
        validation = ValidateSpeed(train, _speedLimit);
        if (!validation.IsSuccess)
            return validation;

        (bool success, double time) = train.SimulateTravel(PathDistance);

        return success
            ? TraversalResult.Success(time, "Train traversed powered path successfully.")
            : TraversalResult.Fail("Train failed to traverse powered path");
    }
}