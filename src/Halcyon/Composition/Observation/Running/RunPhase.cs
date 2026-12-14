namespace Halcyon.Composition.Observation.Running;

/// <summary>
/// The stages one observed run passes through, in the only order it may (the states of a State
/// pattern): the observer is told, the application runs, the observer is told the outcome. The
/// numeric order is the protocol, so "the next stage" is simply the next value.
/// </summary>
internal enum RunPhase
{
    /// <summary>Nothing has happened yet.</summary>
    Pending = 0,

    /// <summary>The observer is being told the run is starting.</summary>
    Announcing = 1,

    /// <summary>The application is running.</summary>
    Performing = 2,

    /// <summary>The observer is being told the outcome; after this the run is over and cannot be repeated.</summary>
    Concluding = 3,
}
