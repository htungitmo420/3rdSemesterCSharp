using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Trains;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1Tests
{
    [Fact]
    public void Scenario_1_Success()
    {
        var train = new Train(2000, 800, 300);
        train.SetSpeed(80);

        var route = new Route(150);

        route.AddSection(new PoweredPath(200, 20, 150));
        route.AddSection(new NormalPath(300));

        TraversalResult result = route.SimulateRoute(train);

        Assert.True(result.IsSuccess, $"Expected the scenario to succeed. Failure details: {result.Message}");
    }

    [Fact]
    public void Scenario_2_Failure()
    {
        var train = new Train(1500, 200, 250);
        train.SetSpeed(60);

        var route = new Route(80);

        route.AddSection(new PoweredPath(150, 300, 120));
        route.AddSection(new NormalPath(200));

        TraversalResult result = route.SimulateRoute(train);

        Assert.False(result.IsSuccess, $"Expected the scenario to fail. Actual result: {result.Message}");
    }

    [Fact]
    public void Scenario_3_Success()
    {
        var train = new Train(1800, 400, 250);
        train.SetSpeed(60);

        var route = new Route(120);

        route.AddSection(new PoweredPath(100, 15, 120));
        route.AddSection(new NormalPath(150));
        route.AddSection(new Station(20, 120));
        route.AddSection(new NormalPath(180));

        TraversalResult result = route.SimulateRoute(train);

        Assert.True(result.IsSuccess, $"Expected the scenario to succeed. Failure details: {result.Message}");
    }

    [Fact]
    public void Scenario_4_Failure()
    {
        var train = new Train(1200, 600, 200);
        train.SetSpeed(90);

        var route = new Route(120);

        route.AddSection(new PoweredPath(150, 150, 80));
        route.AddSection(new Station(10, 70));
        route.AddSection(new NormalPath(100));

        TraversalResult result = route.SimulateRoute(train);

        Assert.False(result.IsSuccess, $"Expected the scenario to fail. Actual result: {result.Message}");
    }

    [Fact]
    public void Scenario_5_Failure()
    {
        var train = new Train(1600, 450, 220);
        train.SetSpeed(70);

        var route = new Route(90);

        route.AddSection(new PoweredPath(200, 180, 110));
        route.AddSection(new NormalPath(100));
        route.AddSection(new Station(25, 120));
        route.AddSection(new NormalPath(150));

        TraversalResult result = route.SimulateRoute(train);

        Assert.False(result.IsSuccess, $"Expected the scenario to fail. Actual result: {result.Message}");
    }

    [Fact]
    public void Scenario_6_Success()
    {
        var train = new Train(2200, 550, 250);
        train.SetSpeed(60);

        var route = new Route(120);

        route.AddSection(new PoweredPath(150, 40, 130));
        route.AddSection(new NormalPath(120));
        route.AddSection(new PoweredPath(100, -80, 130));
        route.AddSection(new Station(20, 90));
        route.AddSection(new NormalPath(180));
        route.AddSection(new PoweredPath(120, 40, 130));
        route.AddSection(new NormalPath(150));
        route.AddSection(new PoweredPath(100, -70, 130));

        TraversalResult result = route.SimulateRoute(train);

        Assert.True(result.IsSuccess, $"Expected the scenario to succeed. Failure details: {result.Message}");
    }

    [Fact]
    public void Scenario_7_Failure()
    {
        var train = new Train(1000, 500, 150);
        train.SetSpeed(0);

        var route = new Route(120);

        route.AddSection(new NormalPath(200));

        TraversalResult result = route.SimulateRoute(train);

        Assert.False(result.IsSuccess, $"Expected the scenario to fail. Actual result: {result.Message}");
    }

    [Fact]
    public void Scenario_8_Failure()
    {
        var train = new Train(1500, 350, 200);
        train.SetSpeed(60);

        var route = new Route(110);

        route.AddSection(new PoweredPath(100, 200, 120));
        route.AddSection(new PoweredPath(100, -240, 120));

        TraversalResult result = route.SimulateRoute(train);

        Assert.False(result.IsSuccess, $"Expected the scenario to fail. Actual result: {result.Message}");
    }
}