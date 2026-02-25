namespace Itmo.ObjectOrientedProgramming.Lab1.Trains;

public class Train(double mass, double precision, double maxForce)
{
    public double Mass { get; } = mass;

    public double Precision { get; } = precision;

    public double MaxForce { get; } = maxForce;

    public double Speed { get; private set; } = 0;

    public double Acceleration { get; private set; } = 0;

    public void SetSpeed(double speed)
    {
        Speed = speed;
    }

    public bool ApplyForce(double force)
    {
        if (Math.Abs(force) > MaxForce)
            return false;

        Acceleration = force / Mass;
        return true;
    }

    public (bool Success, double Duration) SimulateTravel(double pathLength)
    {
        if (pathLength <= 0 || (Speed <= 0 && Acceleration <= 0))
            return (false, 0);

        double currentSpeed = Speed;
        double elapsedTime = 0;
        double distanceLeft = pathLength;

        while (distanceLeft > 0)
        {
            currentSpeed += Acceleration * Precision;

            if (currentSpeed < 0)
                return (false, elapsedTime);

            double stepDistance = currentSpeed * Precision;

            if (stepDistance >= distanceLeft)
            {
                elapsedTime += distanceLeft / currentSpeed;
                Speed = currentSpeed;
                return (true, elapsedTime);
            }

            distanceLeft -= stepDistance;
            elapsedTime += Precision;
        }

        Speed = currentSpeed;
        return (true, elapsedTime);
    }
}