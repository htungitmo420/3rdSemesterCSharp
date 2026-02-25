using Itmo.ObjectOrientedProgramming.Lab1.Trains;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class Station : RouteSection
{
    private readonly double _speedLimit;

    public override double PathDistance { get; }

    public Station(double distance, double speedLimit)
    {
        PathDistance = distance > 0 ? distance : 0;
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

        if (train.Speed > 0)
        {
            double brakingForce = -(train.Mass * train.Acceleration);
            if (!train.ApplyForce(brakingForce))
                return TraversalResult.Fail("The train could not be stopped at station.");
        }

        (bool success, double travelTime) = train.SimulateTravel(PathDistance);

        return success
            ? TraversalResult.Success(travelTime, "Train stopped and departed from station.")
            : TraversalResult.Fail("Train failed to traverse station path.");
    }
}