using Itmo.ObjectOrientedProgramming.Lab1.Trains;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class Route
{
    private readonly List<RouteSection> _sections = [];
    private readonly double _speedLimit;

    public Route(double speedLimit)
    {
        _speedLimit = speedLimit;
    }

    public void AddSection(RouteSection section)
    {
        _sections.Add(section);
    }

    public TraversalResult SimulateRoute(Train train)
    {
        if (train == null)
            return TraversalResult.Fail("Train cannot be null.");

        if (train.Speed <= 0 && _sections.Count == 0)
            return TraversalResult.Fail("Route has no sections and train is not moving.");

        double elapsedTime = 0;

        foreach (RouteSection section in _sections)
        {
            if (train.Speed > _speedLimit)
                return TraversalResult.Fail("Train exceeded route speed limit before entering section.", elapsedTime);

            TraversalResult sectionResult = section.TraverseSection(train);

            if (!sectionResult.IsSuccess)
                return TraversalResult.Fail(sectionResult.Message ?? "Train failed to complete a section.", elapsedTime);

            elapsedTime += sectionResult.Time;
        }

        return train.Speed > _speedLimit
            ? TraversalResult.Fail("Train exceeded route speed limit at end of route.", elapsedTime)
            : TraversalResult.Success(elapsedTime, "Train successfully completed route.");
    }
}