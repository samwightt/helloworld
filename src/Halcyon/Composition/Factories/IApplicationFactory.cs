using Halcyon.Application;

namespace Halcyon.Composition.Factories;

/// <summary>Builds a fully wired <see cref="IApplication"/>; the composition root's seam.</summary>
public interface IApplicationFactory
{
    /// <summary>Creates an application with all of its collaborators wired up.</summary>
    /// <returns>A new, ready-to-run application.</returns>
    IApplication Create();
}
