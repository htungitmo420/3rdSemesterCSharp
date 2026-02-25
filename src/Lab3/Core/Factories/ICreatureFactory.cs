using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;

public interface ICreatureFactory
{
    CreatureTemplate Build();
}
